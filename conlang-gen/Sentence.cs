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

        static string BrothersSentence()
        {

            //creating
            //CreateWord("dog", WordType.noun, false);

            //CreateNounPhrase("dog", Case.nominative, "big", "", Definiteness.definite, Plurality.singular, Gender.neuter, false);
            //CreatePossessiveNounPhrase("cat", Case.nominative, CreateNounPhrase("bone", Case.nominative, "tasty"), "small", "", Definiteness.indefinite, Plurality.plural, Gender.feminine);

            //CreateVerbPhrase("run", "quickly", Tense.present, Modality.NULL, Aspect.NULL);

            //And the poor brother should rejoice in God's exaltation
            NounPhrase nom = CreateNounPhrase("brother", Case.nominative, "poor", "", Definiteness.definite, Plurality.singular, Gender.masculine, false);
            NounPhrase acc = CreatePossessiveNounPhrase("God", Case.accusative, CreateNounPhrase("exaltation", Case.nominative), "", "in", Definiteness.NULL, Plurality.NULL, Gender.masculine);
            VerbPhrase verb = CreateVerbPhrase("rejoice", "", Tense.present, Modality.obligative);

            Clause clause1 = CreateClause("and", nom.symbol, acc.symbol, verb.symbol);

            //And the rich brother should rejoice.
            nom = CreateNounPhrase("brother", Case.nominative, "rich", "", Definiteness.definite, Plurality.singular, Gender.masculine, false);
            verb = CreateVerbPhrase("rejoice", "", Tense.present, Modality.obligative);

            Clause clause2 = CreateClause("and", nom.symbol, "", verb.symbol);

            //Because he needs God.
            nom = CreateNounPhrase("third person pronoun", Case.nominative, "", "", Definiteness.NULL, Plurality.singular, Gender.masculine, false);
            acc = CreateNounPhrase("God", Case.nominative, "", "", Definiteness.NULL, Plurality.singular, Gender.masculine, false);
            verb = CreateVerbPhrase("need", "", Tense.present);

            Clause clause3 = CreateClause("because", nom.symbol, acc.symbol, verb.symbol);

            Console.WriteLine();
            Console.WriteLine("And the poor brother should rejoice in God's exaltation. And the rich brother should rejoice. Because he needs God.");
            string sentence = clause1.symbol + " " + clause2.symbol + " " + clause3.symbol;
            Console.WriteLine(sentence);
            return sentence;
        }

        static string FisherwomanSentence()
        {


            //The fisherwoman fishes in the lake near her house.
            NounPhrase nom = CreateNounPhrase("one who fishes", Case.nominative, "", "", Definiteness.definite, Plurality.singular, Gender.feminine, false);
            VerbPhrase verb = CreateVerbPhrase("fish", "", Tense.present, Modality.NULL, Aspect.continuous);
            NounPhrase appendVerb = CreateNounPhrase("lake", Case.nominative, "", "in", Definiteness.definite, Plurality.singular);
            NounPhrase appendVerb2 = CreatePossessiveNounPhrase("third person pronoun", Case.accusative, CreateNounPhrase("house", Case.nominative, "small", "near"), "","", Definiteness.definite, Plurality.NULL, Gender.feminine);
            Clause clause4 = CreateClause("", nom.symbol, "", verb.symbol + " " + appendVerb.symbol + " " + appendVerb2.symbol);

            //She caught nine fish.
            nom = CreateNounPhrase("third person pronoun", Case.nominative, "", "", Definiteness.definite, Plurality.singular, Gender.feminine, false);
            NounPhrase acc = CreateNounPhrase("fish", Case.nominative, "", "", Definiteness.NULL, Plurality.singular, Gender.feminine, false);
            verb = CreateVerbPhrase("catch", "", Tense.past);
            Clause clause5 = CreateClause("", nom.symbol, acc.symbol, verb.symbol);

            //Three were rotting.
            nom = CreateNounPhrase("three", Case.nominative, "", "", Definiteness.NULL, Plurality.plural, Gender.feminine, false);
            verb = CreateVerbPhrase("rot", "", Tense.past, Modality.NULL, Aspect.continuous);
            Clause clause6 = CreateClause("", nom.symbol, "", verb.symbol);

            //Five were aberrant.
            nom = CreateNounPhrase("five", Case.nominative, "", "", Definiteness.NULL, Plurality.plural, Gender.feminine, false);
            verb = CreateVerbPhrase("aberrant", "", Tense.past);
            Clause clause7 = CreateClause("", nom.symbol, "", verb.symbol);

            //One was healthy.
            nom = CreateNounPhrase("one", Case.nominative, "", "", Definiteness.NULL, Plurality.singular, Gender.feminine, false);
            verb = CreateVerbPhrase("healthy", "", Tense.past);
            Clause clause8 = CreateClause("", nom.symbol, "", verb.symbol);

            //The fisherwoman must catch a larger amount of fish.
            nom = CreateNounPhrase("one who fishes", Case.nominative, "", "", Definiteness.definite, Plurality.singular, Gender.feminine, false);
            acc = CreateNounPhrase("amount", Case.nominative, "larger", "", Definiteness.indefinite, Plurality.singular, Gender.neuter, false);
            NounPhrase appendNoun = CreateNounPhrase("fish", Case.nominative, "", "of", Definiteness.NULL, Plurality.plural);
            verb = CreateVerbPhrase("catch", "", Tense.future, Modality.obligative);
            Clause clause9 = CreateClause("", nom.symbol, acc.symbol + " " + appendNoun.symbol, verb.symbol);

            //Or her hungry children will starve.
            nom = CreatePossessiveNounPhrase("third person pronoun", Case.accusative, CreateNounPhrase("child", Case.nominative, "hungry", "", Definiteness.NULL, Plurality.plural), "", "", Definiteness.definite, Plurality.singular, Gender.feminine);
            verb = CreateVerbPhrase("starve", "", Tense.future, Modality.conditional);
            Clause clause10 = CreateClause("or", nom.symbol, "", verb.symbol);

            Console.WriteLine();
            Console.WriteLine("The fisherwoman is fishing in the lake near her house. She caught nine fish. Three were rotting. Five were aberrant. One was healthy. The fisherwoman must catch a larger amount of fish. Or her children will starve.");
            string sentence = clause4.symbol + " " + clause5.symbol + " " + clause6.symbol + " " + clause7.symbol + " " + clause8.symbol + " " + clause9.symbol + " " + clause10.symbol;
            Console.WriteLine(sentence);
            return sentence;

        }            


    }
}  




