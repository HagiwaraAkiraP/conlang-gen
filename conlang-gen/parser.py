#!/usr/bin/env python3
"""
english_parser.py
Simple English parser that outputs JSON with tokens, POS, dependency info,
named entities, noun chunks and sentence splits using spaCy.
Usage:
  pip install spacy
  python -m spacy download en_core_web_sm
  python english_parser.py "Book a flight from NYC to London on July 20"
Or:
  echo "My text" | python english_parser.py
"""
import sys
import json
import argparse
from typing import List, Dict
from annotated_types import doc
import spacy

def doc_to_json(doc) -> Dict:
    sentences = []
    for sent in doc.sents:
        tokens = []
        for token in sent:
            tokens.append({
                "text": token.text,
                "lemma": token.lemma_,
                "pos": token.pos_,
                "tag": token.tag_,
                "dep": token.dep_,
                "head_text": token.head.text,
                "head_i": token.head.i,
                "i": token.i,
                "is_stop": token.is_stop,
                "orth": token.text_with_ws
            })
        # entities inside this sentence
        ents = []
        for ent in doc.ents:
            if ent.start >= sent.start and ent.end <= sent.end:
                ents.append({
                    "text": ent.text,
                    "label": ent.label_,
                    "start_char": ent.start_char,
                    "end_char": ent.end_char,
                    "start_token": ent.start,
                    "end_token": ent.end
                })
        noun_chunks = []
        for nc in doc.noun_chunks:
            if nc.start >= sent.start and nc.end <= sent.end:
                noun_chunks.append({
                    "text": nc.text,
                    "start_token": nc.start,
                    "end_token": nc.end
                })
        sentences.append({
            "text": sent.text,
            "start_char": sent.start_char,
            "end_char": sent.end_char,
            "tokens": tokens,
            "entities": ents,
            "noun_chunks": noun_chunks
        })

    # overall entities (global)
    entities = [{
        "text": ent.text,
        "label": ent.label_,
        "start_char": ent.start_char,
        "end_char": ent.end_char,
        "start_token": ent.start,
        "end_token": ent.end
    } for ent in doc.ents]

    return {
        "text": doc.text,
        "len": len(doc),
        "ents_count": len(doc.ents),
        "entities": entities,
        "sentences": sentences
    }


def _lemma_value(token):
    lemma = token.lemma_.strip()
    if not lemma or lemma == "-PRON-":
        return token.text.strip()
    return lemma


def _phrase_gender(token):
    pronoun_map = {
        "he": "masculine",
        "him": "masculine",
        "his": "masculine",
        "she": "feminine",
        "her": "feminine",
        "hers": "feminine",
        "it": "neuter",
        "its": "neuter",
        "they": "neuter",
        "them": "neuter",
        "their": "neuter",
        "we": "neuter",
        "i": "neuter",
        "you": "neuter",
    }
    text = token.text.lower()
    if text in pronoun_map:
        return pronoun_map[text]
    if token.pos_ == "PRON":
        return "neuter"
    if token.pos_ in {"NOUN", "PROPN"}:
        return "neuter"
    return "neuter"


def _phrase_definiteness(token):
    if token.pos_ == "PRON":
        pronouns = {"i", "you", "he", "she", "it", "we", "they", "me", "him", "her", "us", "them"}
        if token.text.lower() in pronouns:
            return "definite"
    for child in token.children:
        if child.dep_ == "det" and child.text.lower() in {"the", "this", "that", "these", "those"}:
            return "definite"
        if child.dep_ == "det" and child.text.lower() in {"a", "an", "some", "any"}:
            return "indefinite"
    return "indefinite"


def _phrase_plurality(token):
    if token.pos_ == "PRON":
        singular_pronouns = {"i", "you", "he", "she", "it", "me", "him", "her"}
        plural_pronouns = {"we", "they", "us", "them", "their"}
        if token.text.lower() in singular_pronouns:
            return "singular"
        if token.text.lower() in plural_pronouns:
            return "plural"
    if token.tag_ in {"NNS", "NNPS"}:
        return "plural"
    if token.tag_ in {"NN", "NNP"}:
        return "singular"
    return "singular"


def _phrase_from_token(token, grammatical_case, positional_meaning=""):
    return {
        "meaning": _lemma_value(token),
        "grammaticalCase": grammatical_case,
        "adjectiveMeaning": "",
        "positionalMeaning": positional_meaning,
        "definiteness": _phrase_definiteness(token),
        "plurality": _phrase_plurality(token),
        "gender": _phrase_gender(token),
        "possessive": token.pos_ == "PRON" and token.text.lower() in {
            "my", "your", "his", "her", "its", "our", "their",
            "mine", "yours", "hers", "ours", "theirs"
        }
    }


def _collect_phrase_entries(head_token, grammatical_case, positional_meaning=""):
    if head_token is None:
        return []

    # NOTE: Numeric modifiers such as "nine" in "nine fish" are not currently
    # included in the noun phrase representation. They may require a downstream
    # design decision because they affect quantity semantics, plural agreement,
    # and how the object phrase is structured in the CG JSON. We intentionally
    # leave this as a documented follow-up rather than choosing a specific
    # representation prematurely.
    subtree = [token for token in head_token.subtree if token.pos_ not in {"PUNCT", "SPACE"}]
    pronouns = sorted([token for token in subtree if token.pos_ == "PRON"], key=lambda token: token.i)
    nouns = sorted([token for token in subtree if token.pos_ in {"NOUN", "PROPN"}], key=lambda token: token.i)

    phrase_entries = []
    for token in pronouns:
        phrase_entries.append(_phrase_from_token(token, grammatical_case, positional_meaning))
    for token in nouns:
        phrase_entries.append(_phrase_from_token(token, grammatical_case, positional_meaning))

    if not phrase_entries and head_token.pos_ in {"PRON", "NOUN", "PROPN"}:
        phrase_entries = [_phrase_from_token(head_token, grammatical_case, positional_meaning)]
    return phrase_entries


def _verb_tense(verb):
    lowered = verb.text.lower()
    if lowered in {"will", "shall"}:
        return "future"
    if any(aux.text.lower() in {"will", "shall"} for aux in verb.lefts):
        return "future"
    if verb.tag_ in {"VBD", "VBN"}:
        return "past"
    if verb.tag_ in {"VBP", "VBZ", "VBG"}:
        return "present"
    if any(aux.text.lower() in {"was", "were", "had", "has", "have"} for aux in verb.lefts):
        return "past" if any(aux.text.lower() in {"was", "were", "had"} for aux in verb.lefts) else "present"
    return "NULL"


def _verb_modality(verb):
    lowered = verb.text.lower()
    if lowered in {"can", "could", "may", "might", "must", "shall", "should", "will", "would"}:
        if lowered in {"can", "may", "must", "shall"}:
            return "indicative"
        if lowered in {"could", "might", "should", "would"}:
            return "conditional"
        return "indicative"
    if any(aux.text.lower() in {"can", "could", "may", "might", "must", "shall", "should", "will", "would"} for aux in verb.lefts):
        aux = next(aux for aux in verb.lefts if aux.text.lower() in {"can", "could", "may", "might", "must", "shall", "should", "will", "would"})
        lowered_aux = aux.text.lower()
        if lowered_aux in {"could", "might", "should", "would"}:
            return "conditional"
        if lowered_aux == "must":
            return "obligative"
        return "indicative"
    return "indicative"


def _verb_aspect(verb):
    if any(aux.text.lower() in {"is", "am", "are", "was", "were"} for aux in verb.lefts):
        if verb.tag_ == "VBG":
            return "continuous"
    if any(aux.text.lower() in {"has", "have", "had"} for aux in verb.lefts):
        return "perfective"
    if verb.tag_ == "VBG":
        return "continuous"
    return "NULL"


def _verb_adverb_meaning(verb):
    adverbs = [child for child in verb.children if child.pos_ == "ADV"]
    if not adverbs:
        return ""
    return _lemma_value(adverbs[0])


def doc_to_cg_json(doc) -> Dict:
    sentence_text = doc.text.strip() if hasattr(doc, "text") else ""
    clauses = []

    for verb in [token for token in doc if token.pos_ == "VERB"]:
        nominative_tokens = [child for child in verb.children if child.dep_ in {"nsubj", "nsubjpass"}]
        accusative_tokens = [child for child in verb.children if child.dep_ in {"dobj", "obj", "iobj"}]
        if not nominative_tokens and verb.dep_ in {"nsubj", "nsubjpass"}:
            nominative_tokens = [verb]
        if not accusative_tokens and verb.dep_ in {"dobj", "obj"}:
            accusative_tokens = [verb]

        nominative = []
        for token in nominative_tokens:
            nominative.extend(_collect_phrase_entries(token, "nominative"))
        if not nominative and verb.dep_ in {"nsubj", "nsubjpass"}:
            nominative = _collect_phrase_entries(verb, "nominative")

        accusative = []
        for token in accusative_tokens:
            accusative.extend(_collect_phrase_entries(token, "accusative"))
        if not accusative and verb.dep_ in {"dobj", "obj"}:
            accusative = _collect_phrase_entries(verb, "accusative")

        appendations = []
        for child in verb.children:
            if child.dep_ == "prep":
                prep_objects = [grandchild for grandchild in child.children if grandchild.dep_ in {"pobj", "obj", "dobj", "nmod"}]
                for grandchild in sorted(prep_objects, key=lambda t: t.i):
                    phrase_entries = _collect_phrase_entries(grandchild, "accusative", positional_meaning=child.text.lower())
                    if phrase_entries:
                        appendations.append(phrase_entries)

        clauses.append({
            "conjunctionMeaning": "",
            "nominative": nominative,
            "accusative": accusative,
            "verbPhrase": {
                "meaning": _lemma_value(verb),
                "adverbMeaning": _verb_adverb_meaning(verb),
                "tense": _verb_tense(verb),
                "modality": _verb_modality(verb),
                "aspect": _verb_aspect(verb),
                "appendations": appendations
            }
        })

    return {
        "sentences": [{
            "translation": sentence_text,
            "clauses": clauses
        }]
    }


def main():
    parser = argparse.ArgumentParser(description="English -> JSON parser (spaCy)")
    parser.add_argument("text", nargs="?", help="Text to parse. If omitted, read stdin.")
    parser.add_argument("-m", "--model", default="en_core_web_sm", help="spaCy model to use")
    parser.add_argument("-o", "--output", help="Optional path to save the JSON output")
    parser.add_argument("-v", "--visualize", action="store_true", help="Launch the spaCy dependency visualizer server for the parsed document")
    args = parser.parse_args()

    if args.text:
        text = args.text
    else:
        text = sys.stdin.read().strip()
        if not text:
            print("No input provided. Pass text as argument or via stdin.", file=sys.stderr)
            sys.exit(1)

    nlp = spacy.load(args.model)
    doc = nlp(text)
    out = doc_to_cg_json(doc)
    json_text = json.dumps(out, ensure_ascii=False, indent=2)
    print(json_text)

    if args.visualize:
        spacy.displacy.serve(doc, style="dep")

    if args.output:
        with open(args.output, "w", encoding="utf-8") as f:
            f.write(json_text)
            f.write("\n")

if __name__ == "__main__":
    main()