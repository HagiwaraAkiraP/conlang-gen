using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;
using System.Text.Json;

namespace conlang_gen
{
    public class InputNounPhrase
    {
        public string meaning { get; set; }
        public string grammaticalCase { get; set; }
        public string adjectiveMeaning { get; set; }
        public string positionalMeaning { get; set; }
        public string definiteness { get; set; }
        public string plurality { get; set; }
        public string gender { get; set; }
        public bool possessive { get; set; }
    }

    public class InputAccusative
    {
        public string meaning { get; set; }
        public string grammaticalCase { get; set; }
        public string adjectiveMeaning { get; set; }
        public string positionalMeaning { get; set; }
        public string definiteness { get; set; }
        public string plurality { get; set; }
        public string gender { get; set; }
        public bool possessive { get; set; }
    }

    public class InputAppendation
    {
        public string meaning { get; set; }
        public string grammaticalCase { get; set; }
        public string adjectiveMeaning { get; set; }
        public string positionalMeaning { get; set; }
        public string definiteness { get; set; }
        public string plurality { get; set; }
        public string gender { get; set; }
        public bool possessive { get; set; }
    }

    public class InputVerbPhrase
    {
        public string meaning { get; set; }
        public string adverbMeaning { get; set; }
        public string tense { get; set; }
        public string modality { get; set; }
        public string aspect { get; set; }
        public List<List<InputNounPhrase>> appendations { get; set; }
    }

    internal partial class Program
    {
        public class InputClause
        {
            public string conjunctionMeaning { get; set; }
            public List<InputNounPhrase> nominative { get; set; }
            public List<InputNounPhrase> accusative { get; set; }
            public InputVerbPhrase verbPhrase { get; set; }

            public NounPhrase AmalgamateNounPhrases(List<InputNounPhrase> phrases)
            {
                // walk the list of phrases from the end
                // the last one (processed first) uses CreateNounPhrase
                // the others use CreatePossessiveNounPhrase

                NounPhrase result = new NounPhrase();
                for (int i = phrases.Count - 1; i >= 0; i--)
                {
                    InputNounPhrase n = phrases[i];
                    if (i == phrases.Count - 1)
                    {
                        result = CreateNounPhrase(
                            n.meaning,
                            (Case)Enum.Parse(typeof(Case), n.grammaticalCase),
                            n.adjectiveMeaning,
                            n.positionalMeaning,
                            (Definiteness)Enum.Parse(typeof(Definiteness), n.definiteness),
                            (Plurality)Enum.Parse(typeof(Plurality), n.plurality),
                            (Gender)Enum.Parse(typeof(Gender), n.gender),
                            n.possessive);
                    }
                    else
                    {
                        result = CreatePossessiveNounPhrase(
                            n.meaning,
                            (Case)Enum.Parse(typeof(Case), n.grammaticalCase),
                            result,
                            n.adjectiveMeaning,
                            n.positionalMeaning,
                            (Definiteness)Enum.Parse(typeof(Definiteness), n.definiteness),
                            (Plurality)Enum.Parse(typeof(Plurality), n.plurality),
                            (Gender)Enum.Parse(typeof(Gender), n.gender));
                    }
                }
                return result;
            }

            public void Process()
            {
                //process the main noun phrases
                NounPhrase nom = AmalgamateNounPhrases(nominative);
                NounPhrase acc = AmalgamateNounPhrases(accusative);
                                
                // process the verb phrase
                VerbPhrase verb = CreateVerbPhrase(
                    verbPhrase.meaning,
                    verbPhrase.adverbMeaning,
                    (Tense)Enum.Parse(typeof(Tense), verbPhrase.tense),
                    (Modality)Enum.Parse(typeof(Modality), verbPhrase.modality),
                    (Aspect)Enum.Parse(typeof(Aspect), verbPhrase.aspect));

                // process the appendations
                List<NounPhrase> appendations = new List<NounPhrase>();
                foreach (List<InputNounPhrase> appendationList in verbPhrase.appendations)
                {
                    NounPhrase appendation = AmalgamateNounPhrases(appendationList);
                    appendations.Add(appendation);
                }

                string verbSymbol = verb.symbol;
                if (appendations.Count > 0)
                {
                    verbSymbol += " " + string.Join(" ", appendations.ConvertAll(a => a.symbol));
                }

                Clause clause = CreateClause(
                    conjunctionMeaning, 
                    nom.symbol, 
                    acc.symbol, 
                    verbSymbol);

                Log("Clause: " + clause.symbol);
            }
        }


        public class InputSentence
        {
            public string translation { get; set; }
            public List<InputClause> clauses { get; set; }

            public void Process()
            {
                Log("Processing sentence: " + translation);
                foreach (InputClause c in clauses)
                {
                    c.Process();
                }
            }
        }

        public class InputSentences
        {
            public List<InputSentence> sentences { get; set; }

            public void Process()
            {
                foreach (InputSentence s in sentences)
                {
                    //Sentence s = new Sentence(sentence);
                    s.Process();
                }
            }
        }


        static void LoadSentences(string name)
        {
            string filename = name + ".sentences.json";
            if (!File.Exists(filename))
            {   
                Log("Error: " + filename + " does not exist.");
                return;
            }

            using (FileStream fs = new FileStream(filename, FileMode.Open))
            {
                InputSentences inputSentences = JsonSerializer.Deserialize<InputSentences>(fs);
                inputSentences.Process();
            }
        } 
    }
}  




