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
    enum ConsonantType
    {
        //SSP: vowel > glide > liquid > nasal > fricative/affricate > plosive
        approximantGlide = 1,
        approximantLiquid = 2,
        nasal = 3,
        fricative = 4,
        affricate = 4,
        plosive = 5
    };
    enum AffixType
    {
        temp, //temporarily null
        prefix,
        suffix,
        //infix,
        //circumfix
    }

    enum POV
    {
        first,
        second,
        third
    }

    enum Plurality
    {
        singular,
        plural,
        NULL
    }

    enum Gender
    {
        neuter,
        epicene, //gender neutral
        feminine,
        masculine,
        NULL
    }

    enum Case
    {
        nominative,
        accusative
    }

    enum GrammaticalMeaning
    {
        //tense
        past,
        notPast,
        present,
        future,
        notFuture,

        //aspect
        continuous,
        perfective,

        //mood
        indicative,
        conditional,
        obligative,

        //evidential
        directKnowedledge,
        inferential,
        hearsay,

        //definiteness
        definite,
        indefinite,

        //plural
        dual,
        plural,

        //noun class
        masculine,
        feminine,
        neuter,

        //case
        nominative,
        accusative,

        possessive
    }

    enum WordOrder
    {
        SVO,
        SOV,
        VOS,
        VSO,
        OVS,
        OSV
    }

    enum WordType
    {
        noun,
        pronoun,
        propernoun,
        verb,
        conjunction,
        adverb,
        adjective,
        positional
    }

    //noun phrase enums
    enum Definiteness
    {
        definite,
        indefinite,
        NULL
    }

    //plurality
    //gender
    //case

    //verb phrase enums
    enum Aspect
    {
        continuous,
        perfective,
        NULL
    }

    enum Modality
    {
        indicative,
        conditional,
        obligative,
        NULL
    }
    enum Tense
    {
        past,
        notPast,
        present,
        future,
        notFuture,
        NULL
    }

    struct Word()
    {
        public string symbol { get; set; } = "";
        public string meaning { get; set; } = "";

        public WordType type { get; set; }
    }

    struct Consonant()
    {
        public string symbol { get; set; } = ""; //what symbol is used to represent this sound?
        public string pairSymbol { get; set; } = ""; //what is the voiced/less pair
        public bool voiced { get; set; } //is this sound voiced or voiceless
        public int ID { get; set; } = -1; //important as some consonants use the same symbol
        public ConsonantType type { get; set; } //what type of consonant is this? (plosive, fricative, nasal, etc)

        public float chance { get; set; } = 1.0f; //defaults to 100%, used to give a chance rarer sounds will be excluded
    };

    struct Vowel()
    {
        public string symbol { get; set; } = "";
        public string altSymbol { get; set; } = "";
    };

    struct VerbRules()
    {
        //tense
        public bool past { get; set; } = false;
        public bool notPast { get; set; } = false;
        public bool present { get; set; } = false;
        public bool future { get; set; } = false;
        public bool notFuture { get; set; } = false;

        //aspect
        public bool continuous { get; set; } = false; //progressive
        public bool perfective { get; set; } = false; //aorist

        //mood
        public bool indicative { get; set; } = true; //always true
        public bool conditional { get; set; } = false;
        public bool obligative { get; set; } = false;

        //evidentiality
        public bool directKnowledge { get; set; } = false;
        public bool inferential { get; set; } = false;
        public bool hearsay { get; set; } = false;
    }

    struct NounRules()
    {
        //definiteness
        public bool definite { get; set; } = false;
        public bool indefinite { get; set; } = false;

        //pluralisation
        public bool dual { get; set; } = false;
        public bool plural { get; set; } = true; //always true

        //noun class (gender)
        public bool feminine { get; set; } = false;
        public bool masculine { get; set; } = false;
        public bool neuter { get; set; } = false;

        //cases
        public bool nominative { get; set; } = true; //always true
        public bool accusative { get; set; } = true; //always true

        public bool possessive { get; set; } = true; //always true
    }

    struct VerbPhraseRules() //this is very simplified verb phrase rules as the generator can only currently handle verb and noun phrases
    {
        public void Randomise(int seed)
        {   
            Random random = new Random(seed);
            auxPlacementPre = random.Next(0, 2) == 0;
            adverbPlacementPre = random.Next(0, 2) == 0;
        }

        public bool auxPlacementPre { get; set; } 
        public bool auxPlacementPost
        {
            get
            {
                return auxPlacementPre == false;
            }

            set
            {
                auxPlacementPre = !value;
            }
        }

        public bool adverbPlacementPre { get; set; }
        public bool adverbPlacementPost 
        {
            get
            {
                return adverbPlacementPre == false;
            }

            set
            {
                adverbPlacementPre = !value;
            }
        }
    }

    struct NounPhraseRules()
    {
        public void Randomise(int seed)
        {   
            Random random = new Random(seed);
            auxPlacementPre = random.Next(0, 2) == 0;
            adjectivePlacementPre = random.Next(0, 2) == 0;
            positionalPre = random.Next(0, 2) == 0;
        }

        public bool auxPlacementPre { get; set; }
        public bool auxPlacementPost 
        {
            get
            {
                return auxPlacementPre == false;
            }

            set
            {
                auxPlacementPre = !value;
            }
        }

        public bool adjectivePlacementPre { get; set; }
        public bool adjectivePlacementPost 
        {
            get
            {
                return adjectivePlacementPre == false;
            }

            set
            {
                adjectivePlacementPre = !value;
            }
        }

        public bool positionalPre { get; set; }
        public bool positionalPost 
        {
            get
            {
                return positionalPre == false;
            }

            set
            {
                positionalPre = !value;
            }
        }
    }

    struct Pronoun()
    {
        public POV pov { get; set; }
        public Plurality pluralType { get; set; }
        public Gender gender { get; set; }
    }


    struct Affix()
    {
        public AffixType type { get; set; }
        public string symbol { get; set; } = "";

        public List<GrammaticalMeaning> grammaticalMeanings { get; set; } = new List<GrammaticalMeaning>();
    }

    struct Auxillary()
    {
        public string symbol { get; set; } = "";

        public List<GrammaticalMeaning> grammaticalMeanings { get; set; } = new List<GrammaticalMeaning>();
    }

    struct VerbPhrase()
    {
        public string symbol { get; set; } = "";

        public string verb { get; set; } = "";
        public string adverb { get; set; } = "";
        //public List<string> adverbs = new List<string>();
    }

    struct NounPhrase()
    {
        public string symbol { get; set; } = "";
        public Case grammaticalCase;

        public string noun { get; set; } = "";
        public string positional { get; set; } = "";
        public string adjective { get; set; } = "";
        //public List<string> adjectives = new List<string>();
    }

    struct Clause()
    {
        public string symbol { get; set; } = "";

        public string conjunction { get; set; } = "";
        public string nominative { get; set; }
        public string accusative { get; set; }
        public string verbPhrase { get; set; }
    }
    
    internal partial class Program
    {
        static Random random1 = new Random();
        static int seed = random1.Next();
        //static Random random = new Random();
        static Random random = new Random(seed); //defined seed

        static List<Consonant> consonantInventory = new List<Consonant>();
        static List<Vowel> vowelInventory = new List<Vowel>();

        static int onsetLimit;
        static int codaLimit;

        static List<Affix> affixes = new List<Affix>();
        static List<Auxillary> auxillaries = new List<Auxillary>();

        static List<Word> nouns = new List<Word>();
        static List<Word> pronouns = new List<Word>();
        static List<Word> propernouns = new List<Word>();
        static List<Word> verbs = new List<Word>();
        static List<Word> conjunctions = new List<Word>();
        static List<Word> adverbs = new List<Word>();
        static List<Word> adjectives = new List<Word>();
        static List<Word> positionals = new List<Word>();

        static VerbRules verbRules = new VerbRules();
        static NounRules nounRules = new NounRules();

        static VerbPhraseRules verbPhraseRules = new VerbPhraseRules();
        static NounPhraseRules nounPhraseRules = new NounPhraseRules();

        static WordOrder wordOrder;

        //syllable rules
        //onset
        //rule one
        static List<Consonant> syllableOnsetRuleOneExcluded = new List<Consonant>(); //consonants included in this list cannot be a single consonant alone

        //rule two
        static List<List<Consonant>> syllableOnsetRuleTwoFirst = new List<List<Consonant>>(); //consonants included in this list have rule two rules applying to them,
                                                                                              //the first list is the list of rules,
                                                                                              //the second list is the list of consonants that rule applies to
        static List<List<Consonant>> syllableOnsetRuleTwoSecond = new List<List<Consonant>>();//consonants included in this list have rule two rules applying to them,
                                                                                              //the first is the the list of rules
                                                                                              //the second list is the list of consonants that can follow the consonant in the parallel list

        //rule three
        static List<List<Consonant>> syllableOnsetRuleThreeFirst = new List<List<Consonant>>();
        static List<List<Consonant>> syllableOnsetRuleThreeSecond = new List<List<Consonant>>();
        static List<List<Consonant>> syllableOnsetRuleThreeThird = new List<List<Consonant>>();

        //rule four
        static List<List<Consonant>> syllableOnsetRuleFourFirst = new List<List<Consonant>>();
        static List<List<Consonant>> syllableOnsetRuleFourSecond = new List<List<Consonant>>();
        static List<List<Consonant>> syllableOnsetRuleFourThird = new List<List<Consonant>>();
        static List<List<Consonant>> syllableOnsetRuleFourFourth = new List<List<Consonant>>();

        //coda
        //rule one
        static List<Consonant> syllableCodaRuleOneExcluded = new List<Consonant>();

        //rule two
        static List<List<Consonant>> syllableCodaRuleTwoFirst = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleTwoSecond = new List<List<Consonant>>();

        //rule three
        static List<List<Consonant>> syllableCodaRuleThreeFirst = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleThreeSecond = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleThreeThird = new List<List<Consonant>>();

        //rule four
        static List<List<Consonant>> syllableCodaRuleFourFirst = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleFourSecond = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleFourThird = new List<List<Consonant>>();
        static List<List<Consonant>> syllableCodaRuleFourFourth = new List<List<Consonant>>();

        static string logfile;

        public class CommandsType
        {
            public string generate_rules { get; set; }
            public string save_rules { get; set; }
            public string load_rules { get; set; }
            public string save_words { get; set; }
            public string load_words { get; set; }
            public string generate_test_sentences { get; set; }
            public string load_sentences { get; set; }
        }
        //
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");
            Console.WriteLine("Seed: " + seed);
            
            Console.WriteLine(args.Length);
            for (int i = 0; i < args.Length; i++)
            {
                Console.WriteLine(args[i]);
            }

            string commandfile = args[0];
            logfile = args[1];

            //FileStream logstream = new FileStream(logfile, FileMode.Append);

            //Commands item = JsonFileReader.Read<Commands>(commandfile);
            string text = File.ReadAllText(commandfile);
            CommandsType commands = JsonSerializer.Deserialize<CommandsType>(text);            
            
            // check commands are valid
            if(commands == null)
            {
                Log("Error: commands.json is empty or invalid.");
                return;
            }

            // if we are saving rules, check we are not overwriting and existing rule file
            if(commands.save_rules != "")
            {
                string filename = commands.save_rules + ".rules.json";
                if(File.Exists(filename))
                {
                    Log("Error: The specified rules file already exists.");
                    return;
                }
            }

            // if we are saving words, check we are not overwriting and existing word file
            if(commands.save_words != "")
            {
                string filename = commands.save_words + ".words.json";
                if(File.Exists(filename))
                {
                    Log("Error: The specified words file already exists.");
                    return;
                }
            }

            if(commands.generate_rules == "yes")
            {
                //phonology
                CreateSoundInventory();
                CreateSyllableRules();
                CreatePhonotacticWordRules();

                //morphology & syntax
                CreateVerbRules();
                CreateNounRules();

                CreateVerbPhraseRules();
                CreateNounPhraseRules();
                CreateWordOrderRules();

                // save the new language..!
                if(commands.save_rules != "")
                {
                    SaveLanguageRules(commands.save_rules);
                }
            }
            else if(commands.load_rules != "")
            {
                // we are loading a language
                LoadLanguageRules(commands.load_rules);
            }
            else
            {
                Log("Error: generate_rules and load_rules cannot both be no.");
                return;
            }

            if(commands.load_words != "")
            {
                // we are loading some words
                // if we load words that don't match a loaded language rule set 
                // e.g. we load a different rule set, or we generate a new rule set,
                // then we will have some foreign words in out output...!
                LoadLanguageWords(commands.load_words);
            }

            string rules = commands.save_rules != "" ? commands.save_rules : commands.generate_rules == "yes" ? "NEW" : commands.load_rules;
            string words = commands.save_words != "" ? commands.save_words : commands.load_words;
            
            //sentences
            if(commands.generate_test_sentences == "yes")
            {
                Log("S:" + seed + ", R:" + rules + ", W:" + words + ", " + BrothersSentence());
                Log("S:" + seed + ", R:" + rules + ", W:" + words + ", " + FisherwomanSentence());
            }

            if(commands.load_sentences != "")
            {
                LoadSentences(commands.load_sentences);
            }

            if(commands.save_words != "")
            {
                SaveLanguageWords(commands.save_words);
            }
        }

        static void Log(string message)
        {
            if(logfile != null)
            {
                using (StreamWriter log = File.AppendText(logfile))
                {
                    log.WriteLine(message);
                }
            }
            Console.WriteLine(message);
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


            //The fisherwoman is fishing in the lake near her house.
            NounPhrase nom = CreateNounPhrase("one who fishes", Case.nominative, "", "", Definiteness.definite, Plurality.singular, Gender.feminine, false);
            VerbPhrase verb = CreateVerbPhrase("fish", "", Tense.present, Modality.NULL, Aspect.continuous);
            NounPhrase appendVerb = CreateNounPhrase("lake", Case.nominative, "", "in", Definiteness.definite, Plurality.singular);
            NounPhrase appendVerb2 = CreatePossessiveNounPhrase("third person pronoun", Case.accusative, CreateNounPhrase("house", Case.nominative), "small", "near", Definiteness.NULL, Plurality.NULL, Gender.feminine);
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


        struct LanguageRules
        {
            public LanguageRules(){}
            public int seed { get; set; } = Program.seed;
            public List<Consonant> consonantInventory { get; set; } = Program.consonantInventory;
            public List<Vowel> vowelInventory { get; set; } = Program.vowelInventory;
            public int onsetLimit { get; set; } = Program.onsetLimit;
            public int codaLimit { get; set; } = Program.codaLimit;
            public List<Affix> affixes { get; set; } = Program.affixes;
            public List<Auxillary> auxillaries { get; set; } = Program.auxillaries;
            public VerbRules verbRules { get; set; } = Program.verbRules;
            public NounRules nounRules { get; set; } = Program.nounRules;
            public VerbPhraseRules verbPhraseRules { get; set; } = Program.verbPhraseRules;
            public NounPhraseRules nounPhraseRules { get; set; } = Program.nounPhraseRules;
            public WordOrder wordOrder { get; set; } = Program.wordOrder;

            public void ApplyToProgram()
            {
                Program.seed = this.seed;
                Program.consonantInventory = this.consonantInventory;
                Program.vowelInventory = this.vowelInventory;
                Program.onsetLimit = this.onsetLimit;
                Program.codaLimit = this.codaLimit;
                Program.affixes = this.affixes;
                Program.auxillaries = this.auxillaries;
                Program.verbRules = this.verbRules;
                Program.nounRules = this.nounRules;
                Program.verbPhraseRules = this.verbPhraseRules;
                Program.nounPhraseRules = this.nounPhraseRules;
                Program.wordOrder = this.wordOrder;
            }
        };
        struct LanguageWords
        {
            public LanguageWords(){}

            public List<Word> nouns { get; set; } = Program.nouns;
            public List<Word> pronouns { get; set; } = Program.pronouns;
            public List<Word> propernouns { get; set; } = Program.propernouns;
            public List<Word> verbs { get; set; } = Program.verbs;
            public List<Word> conjunctions { get; set; } = Program.conjunctions;
            public List<Word> adverbs { get; set; } = Program.adverbs;
            public List<Word> adjectives { get; set; } = Program.adjectives;
            public List<Word> positionals { get; set; } = Program.positionals;

            public void ApplyToProgram()
            {
                Program.nouns = this.nouns;
                Program.pronouns = this.pronouns;
                Program.propernouns = this.propernouns;
                Program.verbs = this.verbs;
                Program.conjunctions = this.conjunctions;
                Program.adverbs = this.adverbs;
                Program.adjectives = this.adjectives;
                Program.positionals = this.positionals;
            }
        };

        static void LoadLanguageRules(string name)
        {
            string filename = name + ".rules.json";

            if (!File.Exists(filename))
            {
                Log("Error: " + filename + " does not exist.");
                return;
            }

            using (FileStream fs = new FileStream(filename, FileMode.Open))
            {
                LanguageRules languageRules = JsonSerializer.Deserialize<LanguageRules>(fs);
                // Apply the loaded rules to the program
                languageRules.ApplyToProgram();
            }
        }

        static void LoadLanguageWords(string name)
        {
            string filename = name + ".words.json";

            if (!File.Exists(filename))
            {
                Log("Error: " + filename + " does not exist.");
                return;
            }

            using (FileStream fs = new FileStream(filename, FileMode.Open))
            {
                LanguageWords languageWords = JsonSerializer.Deserialize<LanguageWords>(fs);
                // Apply the loaded words to the program
                languageWords.ApplyToProgram();
            }
        }

        static void SaveLanguageRules(string name)
        {
            var pretty = new JsonSerializerOptions { WriteIndented = true };
            string filename = name + ".rules.json";

            LanguageRules languageRules = new LanguageRules();

            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                JsonSerializer.Serialize<LanguageRules>(fs, languageRules, pretty);
            }
        }
        
        static void SaveLanguageWords(string name)
        {
            var pretty = new JsonSerializerOptions { WriteIndented = true };
            string filename = name + ".words.json";

            LanguageWords languageWords = new LanguageWords();

            using (FileStream fs = new FileStream(filename, FileMode.Create))
            {
                JsonSerializer.Serialize<LanguageWords>(fs, languageWords, pretty);
            }
        }

        //phonotactics and phonology
        static void CreateSoundInventory() //picks vowels and consonants from the global inventory to be used for the language
        {
            Consonant[] globalConsonantInventory = new Consonant[32];
            Vowel[] globalVowelInventory = new Vowel[6];
            PopulateGlobalConsonantInventory();
            PopulateGlobalVowelInventory();

            //choose a number of consonants to include (5 to 32)
            int noConsonants = random.Next(5, 33);
            Console.WriteLine("conConsonants = " + noConsonants);

            //choose that number of random consonants
            globalConsonantInventory = globalConsonantInventory.OrderBy(x => random.Next()).ToArray();
            for (int i = 0; i < noConsonants; i++)
            {
                globalConsonantInventory[i].ID = i;
                consonantInventory.Add(globalConsonantInventory[i]);
                Console.WriteLine(consonantInventory[i].symbol);
            }

            //choose whether to include pairs (90% yes, 10% no, some pairs may be included by random)
            int pairs = random.Next(0, 10);
            if (pairs > 0)
            {
                Console.WriteLine("pairs = true");
                for (int i = 0; i < noConsonants; i++)
                {
                    if (consonantInventory[i].pairSymbol != "NULL")
                    {
                        //check if the pair is already in the inventory
                        bool found = consonantInventory.Exists(element =>
                            element.symbol == consonantInventory[i].pairSymbol &&
                            element.pairSymbol == consonantInventory[i].symbol);
                        
                        if (found == false)
                        {
                            consonantInventory.Add(Array.Find(globalConsonantInventory, element =>
                                element.symbol == consonantInventory[i].pairSymbol &&
                                element.pairSymbol == consonantInventory[i].symbol));

                            Console.WriteLine(consonantInventory.Last().symbol);
                        }
                    }
                }
            }

            //choose a number of vowels (2 to 6)
            int noVowels = random.Next(2, 7);
            Console.WriteLine("noVowels = " + noVowels);

            //choose that number of random vowels
            globalVowelInventory = globalVowelInventory.OrderBy(x => random.Next()).ToArray();
            for (int i = 0; i < noVowels; i++)
            {
                vowelInventory.Add(globalVowelInventory[i]);
                Console.WriteLine(vowelInventory[i].symbol);
            }

            void PopulateGlobalConsonantInventory()
            {
                //plosives
                globalConsonantInventory[0].symbol = "b";
                globalConsonantInventory[0].pairSymbol = "p";
                globalConsonantInventory[0].voiced = true;
                globalConsonantInventory[0].type = ConsonantType.plosive;

                globalConsonantInventory[1].symbol = "p";
                globalConsonantInventory[1].pairSymbol = "b";
                globalConsonantInventory[1].voiced = false;
                globalConsonantInventory[1].type = ConsonantType.plosive;

                globalConsonantInventory[2].symbol = "t";
                globalConsonantInventory[2].pairSymbol = "d";
                globalConsonantInventory[2].voiced = true;
                globalConsonantInventory[2].type = ConsonantType.plosive;

                globalConsonantInventory[3].symbol = "d";
                globalConsonantInventory[3].pairSymbol = "t";
                globalConsonantInventory[3].voiced = false;
                globalConsonantInventory[3].type = ConsonantType.plosive;

                globalConsonantInventory[4].symbol = "k";
                globalConsonantInventory[4].pairSymbol = "g";
                globalConsonantInventory[4].voiced = true;
                globalConsonantInventory[4].type = ConsonantType.plosive;

                globalConsonantInventory[5].symbol = "g";
                globalConsonantInventory[5].pairSymbol = "k";
                globalConsonantInventory[5].voiced = false;
                globalConsonantInventory[5].type = ConsonantType.plosive;

                //affricates
                globalConsonantInventory[6].symbol = "j";
                globalConsonantInventory[6].pairSymbol = "ch";
                globalConsonantInventory[6].voiced = true;
                globalConsonantInventory[6].type = ConsonantType.affricate;

                globalConsonantInventory[7].symbol = "ch";
                globalConsonantInventory[7].pairSymbol = "j";
                globalConsonantInventory[7].voiced = false;
                globalConsonantInventory[7].type = ConsonantType.affricate;

                globalConsonantInventory[8].symbol = "dz";
                globalConsonantInventory[8].pairSymbol = "ts";
                globalConsonantInventory[8].voiced = true;
                globalConsonantInventory[8].type = ConsonantType.affricate;
                globalConsonantInventory[8].chance = 0.5f;

                globalConsonantInventory[9].symbol = "ts";
                globalConsonantInventory[9].pairSymbol = "dz";
                globalConsonantInventory[9].voiced = false;
                globalConsonantInventory[9].type = ConsonantType.affricate;
                globalConsonantInventory[9].chance = 0.5f;

                //fricatives
                globalConsonantInventory[10].symbol = "v";
                globalConsonantInventory[10].pairSymbol = "f";
                globalConsonantInventory[10].voiced = true;
                globalConsonantInventory[10].type = ConsonantType.fricative;

                globalConsonantInventory[11].symbol = "f";
                globalConsonantInventory[11].pairSymbol = "v";
                globalConsonantInventory[11].voiced = false;
                globalConsonantInventory[11].type = ConsonantType.fricative;

                globalConsonantInventory[12].symbol = "th";
                globalConsonantInventory[12].pairSymbol = "th";
                globalConsonantInventory[12].voiced = true;
                globalConsonantInventory[12].type = ConsonantType.fricative;
                globalConsonantInventory[12].chance = 0.75f;

                globalConsonantInventory[13].symbol = "th";
                globalConsonantInventory[13].pairSymbol = "th";
                globalConsonantInventory[13].voiced = false;
                globalConsonantInventory[13].type = ConsonantType.fricative;
                globalConsonantInventory[13].chance = 0.75f;

                globalConsonantInventory[14].symbol = "th";
                globalConsonantInventory[14].pairSymbol = "f";
                globalConsonantInventory[14].voiced = true;
                globalConsonantInventory[14].type = ConsonantType.fricative;
                globalConsonantInventory[14].chance = 0.5f;

                globalConsonantInventory[15].symbol = "f";
                globalConsonantInventory[15].pairSymbol = "th";
                globalConsonantInventory[15].voiced = false;
                globalConsonantInventory[15].type = ConsonantType.fricative;
                globalConsonantInventory[15].chance = 0.5f;

                globalConsonantInventory[16].symbol = "z";
                globalConsonantInventory[16].pairSymbol = "s";
                globalConsonantInventory[16].voiced = true;
                globalConsonantInventory[16].type = ConsonantType.fricative;

                globalConsonantInventory[17].symbol = "s";
                globalConsonantInventory[17].pairSymbol = "z";
                globalConsonantInventory[17].voiced = false;
                globalConsonantInventory[17].type = ConsonantType.fricative;

                globalConsonantInventory[18].symbol = "zh";
                globalConsonantInventory[18].pairSymbol = "sh";
                globalConsonantInventory[18].voiced = true;
                globalConsonantInventory[18].type = ConsonantType.fricative;

                globalConsonantInventory[19].symbol = "sh";
                globalConsonantInventory[19].pairSymbol = "zh";
                globalConsonantInventory[19].voiced = false;
                globalConsonantInventory[19].type = ConsonantType.fricative;

                globalConsonantInventory[20].symbol = "h";
                globalConsonantInventory[20].pairSymbol = "h";
                globalConsonantInventory[20].voiced = true;
                globalConsonantInventory[20].type = ConsonantType.fricative;

                globalConsonantInventory[21].symbol = "h";
                globalConsonantInventory[21].pairSymbol = "h";
                globalConsonantInventory[21].voiced = false;
                globalConsonantInventory[21].type = ConsonantType.fricative;

                globalConsonantInventory[22].symbol = "jh";
                globalConsonantInventory[22].pairSymbol = "NULL";
                globalConsonantInventory[22].voiced = false;
                globalConsonantInventory[22].type = ConsonantType.fricative;
                globalConsonantInventory[22].chance = 0.5f;

                //nasals
                globalConsonantInventory[23].symbol = "m";
                globalConsonantInventory[23].pairSymbol = "m";
                globalConsonantInventory[23].voiced = false;
                globalConsonantInventory[23].type = ConsonantType.nasal;

                globalConsonantInventory[24].symbol = "m";
                globalConsonantInventory[24].pairSymbol = "m";
                globalConsonantInventory[24].voiced = true;
                globalConsonantInventory[24].type = ConsonantType.nasal;

                globalConsonantInventory[25].symbol = "n";
                globalConsonantInventory[25].pairSymbol = "n";
                globalConsonantInventory[25].voiced = false;
                globalConsonantInventory[25].type = ConsonantType.nasal;

                globalConsonantInventory[26].symbol = "n";
                globalConsonantInventory[26].pairSymbol = "n";
                globalConsonantInventory[26].voiced = true;
                globalConsonantInventory[26].type = ConsonantType.nasal;

                //approximants
                globalConsonantInventory[27].symbol = "y";
                globalConsonantInventory[27].pairSymbol = "NULL";
                globalConsonantInventory[27].voiced = true;
                globalConsonantInventory[27].type = ConsonantType.approximantGlide;

                globalConsonantInventory[28].symbol = "w";
                globalConsonantInventory[28].pairSymbol = "NULL";
                globalConsonantInventory[28].voiced = true;
                globalConsonantInventory[28].type = ConsonantType.approximantGlide;

                globalConsonantInventory[29].symbol = "r";
                globalConsonantInventory[29].pairSymbol = "NULL";
                globalConsonantInventory[29].voiced = true;
                globalConsonantInventory[29].type = ConsonantType.approximantLiquid;

                globalConsonantInventory[30].symbol = "l";
                globalConsonantInventory[30].pairSymbol = "l";
                globalConsonantInventory[30].voiced = true;
                globalConsonantInventory[30].type = ConsonantType.approximantLiquid;

                globalConsonantInventory[31].symbol = "l";
                globalConsonantInventory[31].pairSymbol = "l";
                globalConsonantInventory[31].voiced = false;
                globalConsonantInventory[31].type = ConsonantType.approximantLiquid;
            }
            void PopulateGlobalVowelInventory()
            {
                globalVowelInventory[0].symbol = "a";
                globalVowelInventory[0].altSymbol = "a";

                globalVowelInventory[1].symbol = "e";
                globalVowelInventory[1].altSymbol = "e";

                globalVowelInventory[2].symbol = "i";
                globalVowelInventory[2].altSymbol = "ee";

                globalVowelInventory[3].symbol = "o";
                globalVowelInventory[3].altSymbol = "o";

                globalVowelInventory[4].symbol = "ó";
                globalVowelInventory[4].altSymbol = "u";

                globalVowelInventory[5].symbol = "u";
                globalVowelInventory[5].altSymbol = "uh";
            }
        }

        static void CreateSyllableRules() //creates the rules for creating syllables to be used by the morphology word creation module
        {
            //CV - consonant-vowel syntactics (wa ki ro)
            //CCVCC- allow for consonants to exist side by side, complex consonant clusters (clip strength)

            //what rules govern where certain sounds can be in a word?
            //SSP: vowel > glide > liquid > nasal > fricative/affricate > plosive
            //option to toggle always SSP

            //onset - optional: governs the start of the syllable

            //nucleus - obligatory: governs the middle of the syllable (can be free standing)

            //coda - optional: governs the end of the syllable

            //rule examples
            //consonant limit (onset and coda - between 0 and 4) onset + coda > 0

            //here user can set their own limits to define their own rules
            onsetLimit = random.Next(0, 5);
            codaLimit = random.Next(0, 5);

            if (onsetLimit + codaLimit == 0)
            {
                int coin = random.Next(0, 2);
                if (coin == 0)
                {
                    onsetLimit = 1;
                }
                else
                {
                    codaLimit = 1;
                }
            }

            Console.WriteLine(""); //take a new line
            Console.WriteLine("onset limit = " + onsetLimit);
            Console.WriteLine("coda limit = " + codaLimit);

            //onset rules (only apply if onset > 0): for each number of onset different rules
            //1: single consonants (all except)
            if (onsetLimit > 0) //if onsets allowed
            {
                consonantInventory = consonantInventory.OrderBy(x => random.Next()).ToList(); //shuffle consonant inventory

                //how many rules for 1 onset are there?
                int ruleNo = random.Next(0, 3);
                
                if(ruleNo >= consonantInventory.Count)
                {
                    ruleNo = 1;
                }

                Console.WriteLine(""); //take a new line
                Console.WriteLine("1 Onset Rules: " + ruleNo);
                for (int i = 0; i < ruleNo; i++) //create rules
                { 
                    syllableOnsetRuleOneExcluded.Add(consonantInventory[i]);

                    Console.WriteLine("exclude " + consonantInventory[i].symbol);
                }

                if (onsetLimit > 1) //if two or more onset consonants allowed
                {
                    //2: based on types (voiced fricative or affricate (all except SSP or non SSP) + nasal or liquid
                    ruleNo = random.Next(0, 5);

                    Console.WriteLine(""); //take a new line
                    Console.WriteLine("2 Onset Rules: " + ruleNo);
                    for (int i = 0; i < ruleNo; i++)
                    {
                        List<Consonant> first = new List<Consonant>();
                        List<Consonant> second = new List<Consonant>();

                        StartRule(ref first);
                        CreateRule(first, ref second);

                        //add a new rule
                        syllableOnsetRuleTwoFirst.Add(first);
                        syllableOnsetRuleTwoSecond.Add(second);

                        Console.WriteLine(""); //take a new line
                    }                        

                    if (onsetLimit > 2) //if three or more onset consonants allowed
                    {
                        //3: based on individual sounds (x (SSP or non SSP) + type + type
                        ruleNo = random.Next(0, 4);

                        Console.WriteLine(""); //take a new line
                        Console.WriteLine("3 Onset Rules: " + ruleNo);
                        for (int i = 0; i < ruleNo; i++)
                        {
                            List<Consonant> first = new List<Consonant>();
                            List<Consonant> second = new List<Consonant>();
                            List<Consonant> third = new List<Consonant>();

                            StartRule(ref first);
                            CreateRule(first, ref second);
                            CreateRule(second, ref third);

                            //add a new rule
                            syllableOnsetRuleThreeFirst.Add(first);
                            syllableOnsetRuleThreeSecond.Add(second);
                            syllableOnsetRuleThreeThird.Add(third);

                            Console.WriteLine(""); //take a new line
                        }


                        if (onsetLimit > 3) //if four onset consonants allowed
                        {
                            //4: based on individual sounds (x + y + type + type)
                            ruleNo = random.Next(0, 3);

                            Console.WriteLine(""); //take a new line
                            Console.WriteLine("4 Onset Rules: " + ruleNo);
                            for (int i = 0; i < ruleNo; i++)
                            {
                                List<Consonant> first = new List<Consonant>();
                                List<Consonant> second = new List<Consonant>();
                                List<Consonant> third = new List<Consonant>();
                                List<Consonant> fourth = new List<Consonant>();

                                StartRule(ref first);
                                CreateRule(first, ref second);
                                CreateRule(second, ref third);
                                CreateRule(third, ref fourth);

                                //add a new rule
                                syllableOnsetRuleFourFirst.Add(first);
                                syllableOnsetRuleFourSecond.Add(second);
                                syllableOnsetRuleFourThird.Add(third);
                                syllableOnsetRuleFourFourth.Add(fourth);

                                Console.WriteLine(""); //take a new line
                            }
                        }
                    }
                }
            }

            //coda rules (only apply if coda > 0)
            if (codaLimit > 0) //if codas allowed
            {
                consonantInventory = consonantInventory.OrderBy(x => random.Next()).ToList(); //shuffle consonant inventory

                //how many rules for 1 onset are there?
                int ruleNo = random.Next(0, 3);

                if (ruleNo >= consonantInventory.Count)
                {
                    ruleNo = 1;
                }

                Console.WriteLine(""); //take a new line
                Console.WriteLine("1 Coda Rules: " + ruleNo);
                for (int i = 0; i < ruleNo; i++) //create rules
                {
                    syllableCodaRuleOneExcluded.Add(consonantInventory[i]);
                    Console.WriteLine("exclude " + consonantInventory[i].symbol);
                }

                if (codaLimit > 1) //if two or more coda consonants allowed
                {
                    //2: based on types (voiced fricative or affricate (all except SSP or non SSP) + nasal or liquid
                    ruleNo = random.Next(0, 5);

                    Console.WriteLine(""); //take a new line
                    Console.WriteLine("2 Coda Rules: " + ruleNo);
                    for (int i = 0; i < ruleNo; i++)
                    {
                        List<Consonant> first = new List<Consonant>();
                        List<Consonant> second = new List<Consonant>();

                        StartRule(ref first);
                        CreateRule(first, ref second);

                        //add a new rule
                        syllableCodaRuleTwoFirst.Add(first);
                        syllableCodaRuleTwoSecond.Add(second);

                        Console.WriteLine(""); //take a new line
                    }

                    if (codaLimit > 2) //if three or more coda consonants allowed
                    {
                        //3: based on individual sounds (x (SSP or non SSP) + type + type
                        ruleNo = random.Next(0, 4);

                        Console.WriteLine(""); //take a new line
                        Console.WriteLine("3 Coda Rules: " + ruleNo);
                        for (int i = 0; i < ruleNo; i++)
                        {
                            List<Consonant> first = new List<Consonant>();
                            List<Consonant> second = new List<Consonant>();
                            List<Consonant> third = new List<Consonant>();

                            StartRule(ref first);
                            CreateRule(first, ref second);
                            CreateRule(second, ref third);

                            //add a new rule
                            syllableCodaRuleThreeFirst.Add(first);
                            syllableCodaRuleThreeSecond.Add(second);
                            syllableCodaRuleThreeThird.Add(third);

                            Console.WriteLine(""); //take a new line
                        }


                        if (codaLimit > 3) //if four coda consonants allowed
                        {
                            //4: based on individual sounds (x + y + type + type)
                            ruleNo = random.Next(0, 3);

                            Console.WriteLine(""); //take a new line
                            Console.WriteLine("4 Coda Rules: " + ruleNo);
                            for (int i = 0; i < ruleNo; i++)
                            {
                                List<Consonant> first = new List<Consonant>();
                                List<Consonant> second = new List<Consonant>();
                                List<Consonant> third = new List<Consonant>();
                                List<Consonant> fourth = new List<Consonant>();

                                StartRule(ref first);
                                CreateRule(first, ref second);
                                CreateRule(second, ref third);
                                CreateRule(third, ref fourth);

                                //add a new rule
                                syllableCodaRuleFourFirst.Add(first);
                                syllableCodaRuleFourSecond.Add(second);
                                syllableCodaRuleFourThird.Add(third);
                                syllableCodaRuleFourFourth.Add(fourth);

                                Console.WriteLine(""); //take a new line
                            }
                        }
                    }
                }
            }

            void StartRule (ref List<Consonant> first)
            {
                //type(s) or sound + type(s) or sound
                int typeNo = random.Next(1, 6); //choose a consonant type at random

                if (random.Next(0, 2) == 0) //get the first part of the rule
                {
                    consonantInventory = consonantInventory.OrderBy(x => random.Next()).ToList(); //shuffle consonant inventory
                    first.Add(consonantInventory[0]); //add a random consonant

                    Console.Write("The single consonant " + first[0].symbol + " begins/end the syllable ");
                }
                else
                {
                    List<Consonant> consonantsOfType = consonantInventory.FindAll(element => (int)element.type == typeNo);

                    if(consonantsOfType.Count() == 0)
                    {
                        Console.WriteLine("Recurring Start Rule");
                        StartRule(ref first);
                    }

                    foreach (Consonant con in consonantsOfType)
                    {
                        first.Add(con);
                    }

                    Console.Write("A consonant of type " + first[0].type + " begins/end the syllable ");
                }
            }

            void CreateRule(List<Consonant> first, ref List<Consonant> second)
            {
                Console.Write(" which is follow by the ");

                //SSP or non SSP
                bool SSP = true;
                if (random.Next(0, 10) == 0)
                {
                    SSP = false;
                }                

                List<Consonant> consonantsOfTypes = new List<Consonant>();
                if (SSP)
                {
                    int conType = (int)first[0].type;
                    consonantsOfTypes = consonantInventory.FindAll(element => (int)element.type <= conType);
                }
                else
                {
                    consonantsOfTypes = consonantInventory;
                }

                if (random.Next(0, 2) == 0) //get the second part of the rule
                {
                    consonantsOfTypes = consonantsOfTypes.OrderBy(x => random.Next()).ToList(); //shuffle
                    second.Add(consonantsOfTypes[0]); //add a random consonant

                    if (!SSP)
                    {
                        Console.Write("not necessarily SSP ");
                    }

                    Console.Write("consonant " + second[0].symbol);
                }
                else
                {
                    int typeNo = (int)first[0].type;
                    if (SSP)
                    {
                        typeNo = random.Next(1, typeNo + 1);
                    }

                    List<Consonant> consonantsOfType = consonantsOfTypes.FindAll(element => (int)element.type == typeNo);
                    
                    if (consonantsOfType.Count() == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Recurring Create Rule");
                        CreateRule(first, ref second);
                    }

                    foreach (Consonant con in consonantsOfType)
                    {
                        second.Add(con);
                    }

                    if (!SSP)
                    {
                        Console.Write("not necessarily SSP ");
                    }

                    Console.Write("consonant of type " + second[0].type);
                }
            }
        }

        static void CreatePhonotacticWordRules()
        {
            //out of scope?
        }

        //morphology
        static void CreateVerbRules()
        {
            //tense = position in time
            int rand = random.Next(0, 3);
            switch(rand)
            {
                case 0: //past + not past
                    verbRules.past = true;
                    verbRules.notPast = true;
                    break;
                case 1: //future + not future
                    verbRules.future = true;
                    verbRules.notFuture = true;
                    break;
                case 2: //past + present + future
                    verbRules.past = true;
                    verbRules.present = true;
                    verbRules.future = true;
                    break;
            }

            //aspect = extension of action in time
            verbRules.continuous = SetRuleRandom(); //continuous/progressive (action which is ongoing)
            verbRules.perfective = SetRuleRandom(); //perfective (action seen as a completed whole)

            //mood = reality of action
            //indicative = a factual statement (He works at that shop, He used to work at that shop, He will work at that shop)
            verbRules.conditional = SetRuleRandom(); //conditional (he would go)
            verbRules.obligative = SetRuleRandom(); //he should go

            //evidentiality = evidence of action
            if(SetRuleRandom())
            {
                verbRules.directKnowledge = true;
                verbRules.inferential = SetRuleRandom(); //speaker experienced the circumstance
                verbRules.hearsay = SetRuleRandom();
            }

            //create lexical info
            //tense
            //how is tense indicated?
            bool affix = false;
            bool aux = false;

            CreateTenseInfo();

            //aspect
            if(verbRules.continuous)
            {
                bool present = true;
                bool past = SetRuleRandom();
                bool future = SetRuleRandom();

                bool notPast = true;
                bool notFuture = true;

                if (present && verbRules.present)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (notPast && verbRules.notPast)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (notFuture && verbRules.notFuture)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (past)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (future)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }
            }

            if (verbRules.perfective)
            {
                bool present = SetRuleRandom();
                bool past = true;
                bool future = SetRuleRandom();

                bool notPast = SetRuleRandom();
                bool notFuture = true;

                if (present && verbRules.present)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (notPast && verbRules.notPast)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (notFuture && verbRules.notFuture)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (past)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (future)
                {
                    if (affix)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }
            }

            //modality
            if(verbRules.conditional || verbRules.obligative)
            {
                OneOrOther(ref affix, ref aux);

                if (verbRules.conditional)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.conditional);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }

                if (verbRules.obligative)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.obligative);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }
            }

            //evidentiality cut for time
            void CreateTenseInfo()
            {
                bool placement = false;
                bool morph = false;
                if (!verbRules.present)
                {
                    OneOrOther(ref placement, ref morph);
                }
                else
                {
                    morph = true;
                }

                OneOrOther(ref affix, ref aux);

                if (placement)
                {
                    string symbol = RecurAndValidate();
                    aux = false;
                    affix = true;

                    if (verbRules.past && verbRules.notPast)
                    {
                        bool pastPrefix = SetRuleRandom();

                        if (pastPrefix)
                        {
                            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                            meaning.Add(GrammaticalMeaning.past);
                            CreateAffix(meaning, symbol, AffixType.prefix);

                            List<GrammaticalMeaning> meaning2 = new List<GrammaticalMeaning>();
                            meaning2.Add(GrammaticalMeaning.notPast);
                            CreateAffix(meaning2, symbol, AffixType.suffix);
                        }
                        else
                        {
                            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                            meaning.Add(GrammaticalMeaning.past);
                            CreateAffix(meaning, symbol, AffixType.suffix);

                            List<GrammaticalMeaning> meaning2 = new List<GrammaticalMeaning>();
                            meaning2.Add(GrammaticalMeaning.notPast);
                            CreateAffix(meaning2, symbol, AffixType.prefix);

                        }
                    }
                    else if (verbRules.future && verbRules.notFuture)
                    {
                        bool futurePrefix = SetRuleRandom();

                        if (futurePrefix)
                        {
                            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                            meaning.Add(GrammaticalMeaning.future);
                            CreateAffix(meaning, symbol, AffixType.prefix);

                            List<GrammaticalMeaning> meaning2 = new List<GrammaticalMeaning>();
                            meaning2.Add(GrammaticalMeaning.notFuture);
                            CreateAffix(meaning2, symbol, AffixType.suffix);
                        }
                        else
                        {
                            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                            meaning.Add(GrammaticalMeaning.future);
                            CreateAffix(meaning, symbol, AffixType.suffix);

                            List<GrammaticalMeaning> meaning2 = new List<GrammaticalMeaning>();
                            meaning2.Add(GrammaticalMeaning.notFuture);
                            CreateAffix(meaning2, symbol, AffixType.prefix);
                        }
                    }
                }
                else if (affix)
                {
                    if (verbRules.past)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        CreateAffix(meaning);
                    }

                    if (verbRules.notPast)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.notPast);
                        CreateAffix(meaning);
                    }

                    if (verbRules.future)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        CreateAffix(meaning);
                    }

                    if (verbRules.notFuture)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.notFuture);
                        CreateAffix(meaning);
                    }

                    if (verbRules.present)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        CreateAffix(meaning);
                    }
                }
                else
                {
                    if (verbRules.past)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.past);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.notPast)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.notPast);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.future)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.future);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.notFuture)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.notFuture);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.present)
                    {
                        List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                        meaning.Add(GrammaticalMeaning.present);
                        CreateAuxillary(meaning);
                    }
                }
            }

            Console.WriteLine();

            bool SetRuleRandom()
            {
                if (random.Next(0, 2) == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            void OneOrOther(ref bool one, ref bool other)
            {
                if (random.Next(0, 2) == 0)
                {
                    one = true;
                    other = false;
                }
                else
                {
                    one = false;
                    other = true;
                }
            }
        }

        static void CreateNounRules()
        {
            //definiteness
            nounRules.definite = setRuleRandom();
            nounRules.indefinite = setRuleRandom();

            nounRules.definite = true;
            nounRules.indefinite = true;

            //pluralisation
            //nounRules.dual = setRuleRandom(10);

            //noun class
            if (setRuleRandom())
            {
                int rand = random.Next(0, 2);
                switch (rand)
                {
                    case 0: //fem + masc
                        nounRules.feminine = true;
                        nounRules.masculine = true;
                        break;
                    case 1: //fem + masc + neuter
                        nounRules.feminine = true;
                        nounRules.masculine = true;
                        nounRules.neuter = true;
                        break;
                }
            }

            if (nounRules.definite || nounRules.indefinite)
            {
                bool affix = false;
                bool aux = false;

                OneOrOther(ref affix, ref aux);

                if(nounRules.definite)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.definite);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }

                if (nounRules.indefinite)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.indefinite);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }
            }

            if(nounRules.plural) //this should always be true
            {
                bool affix = false;
                bool aux = false;

                OneOrOther(ref affix, ref aux);

                if (nounRules.plural)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.plural);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }
            }

            //noun class
            if(nounRules.feminine || nounRules.masculine || nounRules.neuter)
            {
                bool affix = false;
                bool aux = false;

                OneOrOther(ref affix, ref aux);

                if (nounRules.feminine)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.feminine);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }

                if (nounRules.masculine)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.masculine);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }

                if (nounRules.neuter)
                {
                    List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                    meaning.Add(GrammaticalMeaning.neuter);

                    if (affix)
                    {
                        CreateAffix(meaning);
                    }
                    else if (aux)
                    {
                        CreateAuxillary(meaning);
                    }
                }
            }

            if(nounRules.possessive)
            {
                bool affix = false;
                bool aux = false;

                OneOrOther(ref affix, ref aux);

                List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();
                meaning.Add(GrammaticalMeaning.possessive);

                if (affix)
                {
                    CreateAffix(meaning);
                }
                else if (aux)
                {
                    CreateAuxillary(meaning);
                }
            }

            bool setRuleRandom(int max = 2)
            {
                if (random.Next(0, max) == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            void OneOrOther(ref bool one, ref bool other)
            {
                if (random.Next(0, 2) == 0)
                {
                    one = true;
                    other = false;
                }
                else
                {
                    one = false;
                    other = true;
                }
            }
        }

        static void CreateAffix(List<GrammaticalMeaning> grammaticalMeanings, string symbol = "", AffixType type = AffixType.temp)
        {
            Affix newAffix = new Affix();

            if(type == AffixType.temp) 
            {
                if (random.Next(0, 2) == 0)
                {
                    type = AffixType.prefix;
                }
                else
                {
                    type = AffixType.suffix;
                }
            }

            newAffix.type = type;

            if(symbol == "")
            {
                int tempOnset = onsetLimit;
                int tempCoda = codaLimit;

                if(type == AffixType.prefix)
                {
                    codaLimit = 0;
                    symbol = RecurAndValidate();
                    codaLimit = tempCoda;
                }
                else if (type == AffixType.suffix)
                {
                    onsetLimit = 0;
                    symbol = RecurAndValidate();
                    onsetLimit = tempOnset;
                }

                if(symbol == "NOT VALID")
                {
                    Console.WriteLine("Trying to create an auxilary instead...");
                    CreateAuxillary(grammaticalMeanings);

                    return;
                }
            }

            newAffix.symbol = symbol;
            newAffix.grammaticalMeanings = grammaticalMeanings;

            affixes.Add(newAffix);

            string meanings = "";
            foreach(var meaning in grammaticalMeanings)
            {
                meanings += meaning;
            }

            Console.WriteLine("A new affix of type " + type.ToString() + " with the meaning " + meanings + " and the symbol " + symbol + " has been created.");
        }

        static void CreateAuxillary(List<GrammaticalMeaning> grammaticalMeanings, string symbol = "")
        {
            Auxillary newAuxillary = new Auxillary();

            if(symbol == "")
            {
                symbol = RecurAndValidate();
            }

            if(symbol == "NOT VALID")
            {
                Console.WriteLine("AUXILARY INVALID: TAKING NEXT RESULT");

                symbol = CreateSyllable();
            }

            newAuxillary.symbol = symbol;
            newAuxillary.grammaticalMeanings = grammaticalMeanings;

            auxillaries.Add(newAuxillary); 
            
            string meanings = "";
            foreach (var meaning in grammaticalMeanings)
            {
                meanings += meaning.ToString();
            }

            Console.WriteLine("A new auxillary with the meaning " + meanings + " and the symbol " + symbol + " has been created.");
        }
        static string RecurAndValidate()
        {
            bool recur = true;
            string symbol = CreateSyllable();

            int i = 0;

            while (recur && i < 100)
            {
                Console.WriteLine("Validating Affix/Auxilary");
                recur = ValidateSymbol(symbol);

                if(recur)
                {
                    symbol = CreateSyllable();
                }

                i++;
            }

            if(i >= 100)
            {
                Console.WriteLine();
                Console.WriteLine("UNLIKELY TO PRODUCE VALID AUX/AFFIX");
                Console.WriteLine();

                return "NOT VALID";
            }

            return symbol;
        }

        static bool ValidateSymbol(string symbol)
        {
            bool recur = false;
            int i;

            i = auxillaries.FindIndex(x => x.symbol == symbol);

            if (i >= 0)
            {
                recur = true;
            }

            i = affixes.FindIndex(x => x.symbol == symbol);

            if (i >= 0)
            {
                recur = true;
            }

            return recur;
        }

        static string CreateSyllable() //creates a word based on needs
        {
            int vowelCount = vowelInventory.Count();
            int consonantCount = consonantInventory.Count();

            int soundCount = vowelCount + consonantCount;

            int rand = random.Next(1, soundCount + 1);

            string startingSymbol;
            int startingID = -1;

            string endingSymbol;
            int endingID = -1;

            string onset = "";
            string nucleus = "";
            string coda = "";

            bool ruleOneOnset = true;
            bool ruleTwoOnset = false;
            bool ruleThreeOnset = false;
            bool ruleFourOnset = false;

            bool ruleOneCoda = true;
            bool ruleTwoCoda = false;
            bool ruleThreeCoda = false;
            bool ruleFourCoda = false;

            //onset
            if(onsetLimit > 0)
            {
                if (rand > vowelCount)
                {
                    GetStartingConsonant(); //gets a valid starting consonant
                }
                else
                {
                    vowelInventory = vowelInventory.OrderBy(x => random.Next()).ToList();
                    startingSymbol = vowelInventory[0].symbol;
                    startingID = -2; //it is a vowel
                    nucleus = startingSymbol;

                    Console.WriteLine("syllable nucleus = " + nucleus);
                }

                if (startingID != -2) //get onset
                {
                    CreateOnset();
                }
            }

            if (nucleus == "")
            {
                vowelInventory = vowelInventory.OrderBy(x => random.Next()).ToList();
                nucleus = vowelInventory[0].symbol;

                Console.WriteLine("syllable nucleus = " + nucleus);
            }

            //coda
            rand = random.Next(1, soundCount + 1);

            if (codaLimit > 0 && rand > vowelCount)
            {
                GetEndingConsonant(); //gets a valid ending consonant
                CreateCoda();
            }

            Console.WriteLine("Created syllable: " + onset + nucleus + coda);
            return onset + nucleus + coda;

            void CreateOnset()
            {
                onset = startingSymbol;
                Consonant debug = consonantInventory.Find(element => element.ID == startingID);
                int counter = 0;
                int ruleOne = 0;
                int ruleTwo = 0;
                int ruleThree = 0;
                int ruleFour = 0;

                if (ruleOneOnset)
                {
                    counter++;
                    ruleOne = 1;
                }

                if (ruleTwoOnset)
                {
                    counter++;
                    ruleTwo = ruleOne + 1;
                }

                if (ruleThreeOnset)
                {
                    counter++;
                    ruleThree = ruleTwo + 1;
                }

                if (ruleFourOnset)
                {
                    counter++;
                    ruleFour = ruleThree + 1;
                }

                rand = random.Next(1, counter + 1);

                if (rand == ruleOne)
                {
                    //does nothing and finishes
                }
                else if (rand == ruleTwo)
                {
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == startingID), syllableOnsetRuleTwoFirst);

                    int count = syllableOnsetRuleTwoSecond[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleTwoSecond[index][rand].symbol;
                }
                else if (rand == ruleThree)
                {
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == startingID), syllableOnsetRuleThreeFirst);

                    int count = syllableOnsetRuleThreeSecond[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleThreeSecond[index][rand].symbol;

                    count = syllableOnsetRuleThreeThird[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleThreeThird[index][rand].symbol;
                }
                else if (rand == ruleFour)
                {
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == startingID), syllableOnsetRuleFourFirst);

                    int count = syllableOnsetRuleFourSecond[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleFourSecond[index][rand].symbol;

                    count = syllableOnsetRuleFourThird[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleFourThird[index][rand].symbol;

                    count = syllableOnsetRuleFourFourth[index].Count();
                    rand = random.Next(0, count);
                    onset = onset + syllableOnsetRuleFourFourth[index][rand].symbol;
                }

                Console.WriteLine("syllable onset = " + onset);
            }

            void CreateCoda()
            {
                coda = endingSymbol;
                Consonant debug = consonantInventory.Find(element => element.ID == endingID);
                int counter = 0;
                int ruleOne = 0;
                int ruleTwo = 0;
                int ruleThree = 0;
                int ruleFour = 0;

                if (ruleOneCoda)
                {
                    counter++;
                    ruleOne = 1;
                }

                if (ruleTwoCoda)
                {
                    counter++;
                    ruleTwo = ruleOne + 1;
                }

                if (ruleThreeCoda)
                {
                    counter++;
                    ruleThree = ruleTwo + 1;
                }

                if (ruleFourCoda)
                {
                    counter++;
                    ruleFour = ruleThree + 1;
                }

                rand = random.Next(1, counter + 1);

                if (rand == ruleOne)
                {
                    //does nothing and finishes
                }
                else if (rand == ruleTwo)
                {
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == endingID), syllableCodaRuleTwoFirst);

                    int count = syllableCodaRuleTwoSecond[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleTwoSecond[index][rand].symbol + coda;
                }
                else if (rand == ruleThree)
                {
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == endingID), syllableCodaRuleThreeFirst);

                    int count = syllableCodaRuleThreeSecond[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleThreeSecond[index][rand].symbol + coda;

                    count = syllableCodaRuleThreeThird[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleThreeThird[index][rand].symbol + coda;
                }
                else if (rand == ruleFour)
                {                    
                    int index = GetRuleIndex(consonantInventory.Find(element => element.ID == endingID), syllableCodaRuleFourFirst);

                    int count = syllableCodaRuleFourSecond[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleFourSecond[index][rand].symbol + coda;

                    count = syllableCodaRuleFourThird[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleFourThird[index][rand].symbol + coda;

                    count = syllableCodaRuleFourFourth[index].Count();
                    rand = random.Next(0, count);
                    coda = syllableCodaRuleFourFourth[index][rand].symbol + coda;
                }

                Console.WriteLine("syllable coda = " + coda);
            }

            int GetRuleIndex(Consonant startingCon, List<List<Consonant>> ruleList)
            {
                int ruleNo = ruleList.Count();

                for (int i = 0; i < ruleNo; i++)
                {
                    if (ruleList[i].Contains(startingCon))
                    {
                        return i;
                    }
                }

                Console.Error.WriteLine("Consonant " + startingCon.ID + " doesn't have a rule");
                return -1;
            }

            void GetStartingConsonant()
            {
                consonantInventory = consonantInventory.OrderBy(x => random.Next()).ToList();
                ruleOneOnset = true;

                if (syllableOnsetRuleOneExcluded.Contains(consonantInventory[0]))
                {
                    ruleOneOnset = false;
                }

                for (int i = 0; i < syllableOnsetRuleTwoFirst.Count(); i++)
                {
                    if (syllableOnsetRuleTwoFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleTwoOnset = true;
                        break;
                    }
                }

                for (int i = 0; i < syllableOnsetRuleThreeFirst.Count(); i++)
                {
                    if (syllableOnsetRuleThreeFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleThreeOnset = true;
                        break;
                    }
                }

                for (int i = 0; i < syllableOnsetRuleFourFirst.Count(); i++)
                {
                    if (syllableOnsetRuleFourFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleFourOnset = true;
                        break;
                    }
                }

                if (ruleOneOnset || ruleTwoOnset || ruleThreeOnset || ruleFourOnset) //check that the chosen symbol can be first in a syllable
                {
                    startingSymbol = consonantInventory[0].symbol;
                    startingID = consonantInventory[0].ID;
                }
                else
                {
                    Console.WriteLine("Consonant " + consonantInventory[0].ID + " has no rules that let it start a syllable.");
                    Console.WriteLine("Recurring get starting consonant");
                    GetStartingConsonant();
                }
            }

            void GetEndingConsonant()
            {
                consonantInventory = consonantInventory.OrderBy(x => random.Next()).ToList();
                ruleOneCoda = true;

                if (syllableCodaRuleOneExcluded.Contains(consonantInventory[0]))
                {
                    ruleOneCoda = false;
                }

                for (int i = 0; i < syllableCodaRuleTwoFirst.Count(); i++)
                {
                    if (syllableCodaRuleTwoFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleTwoCoda = true;
                        break;
                    }
                }

                for (int i = 0; i < syllableCodaRuleThreeFirst.Count(); i++)
                {
                    if (syllableCodaRuleThreeFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleThreeCoda = true;
                        break;
                    }
                }

                for (int i = 0; i < syllableCodaRuleFourFirst.Count(); i++)
                {
                    if (syllableCodaRuleFourFirst[i].Contains(consonantInventory[0]))
                    {
                        ruleFourCoda = true;
                        break;
                    }
                }

                if (ruleOneCoda || ruleTwoCoda || ruleThreeCoda || ruleFourCoda) //check that the chosen symbol can be last in a syllable
                {
                    endingSymbol = consonantInventory[0].symbol;
                    endingID = consonantInventory[0].ID;
                }
                else
                {
                    Console.WriteLine("Consonant " + consonantInventory[0].ID + " has no rules that let it end a syllable.");
                    Console.WriteLine("Recurring get ending consonant");
                    GetEndingConsonant();
                }
            }
        }

        static void CreateWord(string meaning, WordType type, bool common, int syllableLength = -1)
        {
            if (syllableLength == -1)
            {
                int max = onsetLimit + codaLimit;
                max = 5 - max;

                if (max <= 1)
                {
                    max = 2;
                }

                syllableLength = random.Next(1, max); //how many syllables in a word

                if (common)
                {
                    if(max - 2 < 1)
                    {
                        syllableLength = 1;
                    }
                    else
                    {
                        syllableLength = random.Next(1, max - 2); //common words must be shorter
                    }
                }

                Console.WriteLine("The word will have " +  syllableLength + " syllables.");            
            }

            string wordSymbol = "";
            CreateWordSymbol();

            Word word = new Word();
            word.meaning = meaning;
            word.type = type;
            word.symbol = wordSymbol;

            switch (type)
            {
                case WordType.noun:
                    nouns.Add(word);
                    break;
                case WordType.pronoun:
                    pronouns.Add(word);
                    break;
                case WordType.propernoun:
                    propernouns.Add(word);
                    break;
                case WordType.verb:
                    verbs.Add(word);
                    break;
                case WordType.conjunction:
                    conjunctions.Add(word);
                    break;
                case WordType.adverb:
                    adverbs.Add(word);
                    break;
                case WordType.adjective:
                    adjectives.Add(word);
                    break;
                case WordType.positional:
                    positionals.Add(word);
                    break;
            }

            Console.WriteLine("The word meaning " + meaning + " of type " + type.ToString() + " = " + wordSymbol);
            Console.WriteLine();

            void CreateWordSymbol()
            {
                for (int j = 0; j < syllableLength; j++)
                {
                    wordSymbol += CreateSyllable();
                }

                bool recur = false;
                int i; 

                if (common)
                {
                    switch (type)
                    {
                        case WordType.noun:
                            i = nouns.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.pronoun:
                            i = pronouns.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.propernoun:
                            i = propernouns.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.verb:
                            i = verbs.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.conjunction:
                            i = nouns.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.adverb:
                            i = adverbs.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.adjective:
                            i = adjectives.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                        case WordType.positional:
                            i = positionals.FindIndex(x => x.symbol == wordSymbol);

                            if (i >= 0)
                            {
                                recur = true;
                            }
                            break;
                    }
                }

                if (recur)
                {
                    Console.WriteLine("Recur CreateWordSymbol()");
                    CreateWordSymbol();
                }
            }
        }

        //syntax
        static void CreateVerbPhraseRules()
        {
            Console.WriteLine();

            //OneOrOther( ref verbPhraseRules.auxPlacementPre,  ref verbPhraseRules.auxPlacementPost);
            //OneOrOther( ref verbPhraseRules.adverbPlacementPre,  ref verbPhraseRules.adverbPlacementPost);

            verbPhraseRules.Randomise(seed);

            if (verbPhraseRules.auxPlacementPre)
            {
                Console.WriteLine("This language places auxillaries BEFORE the verb.");
            }
            else
            {
                Console.WriteLine("This language places auxillaries AFTER the verb.");
            }

            if (verbPhraseRules.adverbPlacementPre)
            {
                Console.WriteLine("This language places adverbs BEFORE the verb.");
            }
            else
            {
                Console.WriteLine("This language places adverbs AFTER the verb.");
            }

            /*void OneOrOther( ref bool one,  ref bool other)
            {
                if (random.Next(0, 2) == 0)
                {
                    one = true;
                    other = false;
                }
                else
                {
                    one = false;
                    other = true;
                }
            }*/
        }

        static void CreateNounPhraseRules()
        {
            Console.WriteLine();

            //OneOrOther( nounPhraseRules.auxPlacementPre,  nounPhraseRules.auxPlacementPost);
            //OneOrOther( nounPhraseRules.adjectivePlacementPre,  nounPhraseRules.adjectivePlacementPost);
            //OneOrOther( nounPhraseRules.positionalPre,  nounPhraseRules.positionalPost);
            nounPhraseRules.Randomise(seed);

            if(nounPhraseRules.auxPlacementPre)
            {
                Console.WriteLine("This language places auxillaries BEFORE the noun.");
            }
            else
            {
                Console.WriteLine("This language places auxillaries AFTER the noun.");
            }

            if (nounPhraseRules.adjectivePlacementPre)
            {
                Console.WriteLine("This language places adjectives BEFORE the noun.");
            }
            else
            {
                Console.WriteLine("This language places adjectives AFTER the noun.");
            }

            if (nounPhraseRules.positionalPre)
            {
                Console.WriteLine("This language places positionals BEFORE the noun.");
            }
            else
            {
                Console.WriteLine("This language places positionals AFTER the noun.");
            }

            /*void OneOrOther( bool one,  bool other)
            {
                if (random.Next(0, 2) == 0)
                {
                    one = true;
                    other = false;
                }
                else
                {
                    one = false;
                    other = true;
                }
            }*/
        }

        static void CreateWordOrderRules()
        {
            int rand = random.Next(0, 6);

            wordOrder = (WordOrder)rand;
            
            Console.WriteLine();
            Console.WriteLine("This language uses " + wordOrder.ToString() + " word ordering");
            Console.WriteLine();
        }

        static void CreateClauseConnectionRules()
        {

        }

        //create noun phrase currently only handles one noun and one adjective and cannot feature nested noun phrases except nouns which are possessed (eg his dog or the dog's bone)
        static NounPhrase CreateNounPhrase(string nounMeaning, Case grammaticalCase, string adjectiveMeaning = "", string positionalMeaning = "", Definiteness definiteness = Definiteness.NULL, Plurality plurality = Plurality.NULL, Gender gender = Gender.NULL, bool possessive = false)
        {
            NounPhrase nounPhrase = new NounPhrase();
            Word noun;
            Word adjective;
            Word positional;

            noun = nouns.Find(x => x.meaning == nounMeaning);
            adjective = adjectives.Find(x => x.meaning == adjectiveMeaning);
            positional = positionals.Find(x => x.meaning == positionalMeaning);

            if (noun.meaning != nounMeaning)
            {
                CreateWord(nounMeaning, WordType.noun, false);
                noun = nouns.Find(x => x.meaning == nounMeaning);
            }

            if (adjective.meaning != adjectiveMeaning && adjectiveMeaning != "")
            {
                CreateWord(adjectiveMeaning, WordType.adjective, false);
                adjective = adjectives.Find(x => x.meaning == adjectiveMeaning);
            }

            if (positional.meaning != positionalMeaning && positionalMeaning != "")
            {
                CreateWord(positionalMeaning, WordType.positional, false);
                positional = positionals.Find(x => x.meaning == positionalMeaning);
            }

            nounPhrase.noun = noun.symbol;
            nounPhrase.adjective = adjective.symbol;
            nounPhrase.positional = positional.symbol;

            Affix caseAffix = new Affix();
            Affix definite = new Affix();
            Affix plural = new Affix();
            Affix genderAffix = new Affix();
            Affix possession = new Affix();

            string nounPhraseOnset = "";
            string nounPhraseCoda = "";
            string nounPhraseNucleus = noun.symbol;
            //construct the noun phrase
            if(nounPhraseRules.adjectivePlacementPre && nounPhrase.adjective != null)
            {
                nounPhraseOnset += nounPhrase.adjective + " ";
            }
            else if (nounPhrase.adjective != null)
            {
                nounPhraseCoda = " " + nounPhrase.adjective + nounPhraseCoda;
            }

            if(nounPhraseRules.positionalPre && nounPhrase.positional != null)
            { 
                nounPhraseOnset += nounPhrase.positional + " ";
            }
            else if (nounPhrase.positional != null)
            {
                nounPhraseCoda = " " + nounPhrase.positional + nounPhraseCoda;
            }

            if (grammaticalCase == Case.nominative && nounRules.nominative)
            {
                nounPhrase.grammaticalCase = grammaticalCase;
                PlaceAux(GrammaticalMeaning.nominative, ref caseAffix);
                PlaceAffix(caseAffix);
            }

            if (grammaticalCase == Case.accusative && nounRules.accusative)
            {
                nounPhrase.grammaticalCase = grammaticalCase;
                PlaceAux(GrammaticalMeaning.accusative, ref caseAffix);
                PlaceAffix(caseAffix);
            }

            if (definiteness == Definiteness.definite && nounRules.definite)
            {
                PlaceAux(GrammaticalMeaning.definite, ref definite);
                PlaceAffix(definite);
            }

            if (definiteness == Definiteness.indefinite && nounRules.indefinite)
            {
                PlaceAux(GrammaticalMeaning.indefinite, ref definite);
                PlaceAffix(definite);
            }

            if (plurality == Plurality.plural && nounRules.plural)
            {
                PlaceAux(GrammaticalMeaning.plural, ref plural);
                PlaceAffix(plural);
            }

            if (gender != Gender.NULL && nounRules.feminine)
            {
                switch (gender)
                {
                    case Gender.neuter:
                        PlaceAux(GrammaticalMeaning.neuter, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                    case Gender.feminine:
                        PlaceAux(GrammaticalMeaning.feminine, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                    case Gender.masculine:
                        PlaceAux(GrammaticalMeaning.masculine, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                }
            }
            
            if(possessive)
            {
                PlaceAux(GrammaticalMeaning.possessive, ref possession);
                PlaceAffix(possession);
            }

            nounPhrase.symbol = nounPhraseOnset + nounPhraseNucleus + nounPhraseCoda;
            Console.WriteLine("Noun phrase = " + nounPhrase.symbol);
            Console.WriteLine();

            return nounPhrase; 

            void PlaceAux(GrammaticalMeaning gm, ref Affix affix)
            {
                Auxillary aux = auxillaries.Find(x => x.grammaticalMeanings.Contains(gm) == true);

                if (aux.symbol != "" && aux.symbol != null)
                {
                    if (nounPhraseRules.auxPlacementPre)
                    {
                        nounPhraseOnset += aux.symbol + " ";
                    }
                    else
                    {
                        nounPhraseCoda = " " + aux.symbol + nounPhraseCoda;
                    }
                }

                affix = affixes.Find(x => x.grammaticalMeanings.Contains(gm) == true);
            }

            void PlaceAffix(Affix affix)
            {
                if (affix.symbol != "")
                {
                    if(affix.type == AffixType.prefix)
                    {
                        nounPhraseNucleus = affix.symbol + nounPhraseNucleus;
                    }

                    if(affix.type == AffixType.suffix)
                    {
                        nounPhraseNucleus += affix.symbol;
                    }
                }
            }
        }

        static NounPhrase CreatePossessiveNounPhrase(string nounMeaning, Case grammaticalCase, NounPhrase possessiveNoun, string adjectiveMeaning = "", string positionalMeaning = "", Definiteness definiteness = Definiteness.NULL, Plurality plurality = Plurality.NULL, Gender gender = Gender.NULL)
        {
            NounPhrase nounPhrase = new NounPhrase();
            Word noun;
            Word adjective;
            Word positional;

            noun = nouns.Find(x => x.meaning == nounMeaning);
            adjective = adjectives.Find(x => x.meaning == adjectiveMeaning);
            positional = positionals.Find(x => x.meaning == positionalMeaning);

            if (noun.meaning != nounMeaning)
            {
                CreateWord(nounMeaning, WordType.noun, false);
                noun = nouns.Find(x => x.meaning == nounMeaning);
            }

            if (adjective.meaning != adjectiveMeaning && adjectiveMeaning != "")
            {
                CreateWord(adjectiveMeaning, WordType.adjective, false);
                adjective = adjectives.Find(x => x.meaning == adjectiveMeaning);
            }

            if (positional.meaning != positionalMeaning && positionalMeaning != "")
            {
                CreateWord(positionalMeaning, WordType.positional, false);
                positional = positionals.Find(x => x.meaning == positionalMeaning);
            }

            nounPhrase.noun = noun.symbol;
            nounPhrase.adjective = adjective.symbol;
            nounPhrase.positional = positional.symbol;

            Affix caseAffix = new Affix();
            Affix definite = new Affix();
            Affix plural = new Affix();
            Affix genderAffix = new Affix();
            Affix possession = new Affix();

            string nounPhraseOnset = "";
            string nounPhraseCoda = "";
            string nounPhraseNucleus = noun.symbol;
            //construct the noun phrase
            if (nounPhraseRules.adjectivePlacementPre && nounPhrase.adjective != null)
            {
                nounPhraseOnset += nounPhrase.adjective + " ";
            }
            else if (nounPhrase.adjective != null)
            {
                nounPhraseCoda = " " + nounPhrase.adjective + nounPhraseCoda;
            }

            if (nounPhraseRules.positionalPre && nounPhrase.positional != null)
            {
                nounPhraseOnset += nounPhrase.positional + " ";
            }
            else if (nounPhrase.positional != null)
            {
                nounPhraseCoda = " " + nounPhrase.positional + nounPhraseCoda;
            }

            if (grammaticalCase == Case.nominative && nounRules.nominative)
            {
                nounPhrase.grammaticalCase = grammaticalCase;
                PlaceAux(GrammaticalMeaning.nominative, ref caseAffix);
                PlaceAffix(caseAffix);
            }

            if (grammaticalCase == Case.accusative && nounRules.accusative)
            {
                nounPhrase.grammaticalCase = grammaticalCase;
                PlaceAux(GrammaticalMeaning.accusative, ref caseAffix);
                PlaceAffix(caseAffix);
            }

            if (definiteness == Definiteness.definite && nounRules.definite)
            {
                PlaceAux(GrammaticalMeaning.definite, ref definite);
                PlaceAffix(definite);
            }

            if (definiteness == Definiteness.indefinite && nounRules.indefinite)
            {
                PlaceAux(GrammaticalMeaning.indefinite, ref definite);
                PlaceAffix(definite);
            }

            if (plurality == Plurality.plural && nounRules.plural)
            {
                PlaceAux(GrammaticalMeaning.plural, ref plural);
                PlaceAffix(plural);
            }

            if (gender != Gender.NULL && nounRules.feminine)
            {
                switch (gender)
                {
                    case Gender.neuter:
                        PlaceAux(GrammaticalMeaning.neuter, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                    case Gender.feminine:
                        PlaceAux(GrammaticalMeaning.feminine, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                    case Gender.masculine:
                        PlaceAux(GrammaticalMeaning.masculine, ref genderAffix);
                        PlaceAffix(genderAffix);
                        break;
                }
            }

            if(possessiveNoun.symbol != "")
            {
                nounPhraseCoda += " " + possessiveNoun.symbol;
            }

            nounPhrase.symbol = nounPhraseOnset + nounPhraseNucleus + nounPhraseCoda;

            nounPhrase.symbol = string.Join(" ", nounPhrase.symbol.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            nounPhrase.symbol = nounPhrase.symbol.TrimStart();
            nounPhrase.symbol = nounPhrase.symbol.TrimEnd();

            Console.WriteLine("Possessive noun phrase = " + nounPhrase.symbol);
            Console.WriteLine();

            return nounPhrase;

            void PlaceAux(GrammaticalMeaning gm, ref Affix affix)
            {
                Auxillary aux = auxillaries.Find(x => x.grammaticalMeanings.Contains(gm) == true);

                if (aux.symbol != "" && aux.symbol != null)
                {
                    if (nounPhraseRules.auxPlacementPre)
                    {
                        nounPhraseOnset += aux.symbol + " ";
                    }
                    else
                    {
                        nounPhraseCoda = " " + aux.symbol + nounPhraseCoda;
                    }
                }

                affix = affixes.Find(x => x.grammaticalMeanings.Contains(gm) == true);
            }

            void PlaceAffix(Affix affix)
            {
                if (affix.symbol != "")
                {
                    if (affix.type == AffixType.prefix)
                    {
                        nounPhraseNucleus = affix.symbol + nounPhraseNucleus;
                    }

                    if (affix.type == AffixType.suffix)
                    {
                        nounPhraseNucleus += affix.symbol;
                    }
                }
            }
        }

        static VerbPhrase CreateVerbPhrase(string verbMeaning, string adverbMeaning = "", Tense tense = Tense.NULL, Modality modality = Modality.NULL, Aspect aspect = Aspect.NULL)
        {
            VerbPhrase verbPhrase = new VerbPhrase();
            Word verb;
            Word adverb;

            verb = verbs.Find(x => x.meaning == verbMeaning);
            adverb = adverbs.Find(x => x.meaning == adverbMeaning);

            if (verb.meaning != verbMeaning)
            {
                CreateWord(verbMeaning, WordType.verb, false);
                verb = verbs.Find(x => x.meaning == verbMeaning);
            }

            if (adverb.meaning != adverbMeaning && adverbMeaning != "")
            {
                CreateWord(adverbMeaning, WordType.adverb, false);
                adverb = adverbs.Find(x => x.meaning == adverbMeaning);
            }

            verbPhrase.verb = verb.symbol;
            verbPhrase.adverb = adverb.symbol;

            Affix tenseAffix = new Affix();
            Affix modalityAffix = new Affix();
            Affix aspectAffix = new Affix();

            string verbPhraseOnset = "";
            string verbPhraseCoda = "";
            string verbPhraseNucleus = verb.symbol;
            //construct the noun phrase
            if (nounPhraseRules.adjectivePlacementPre && verbPhrase.adverb != null && verbPhrase.adverb != "")
            {
                verbPhraseOnset += verbPhrase.adverb + " ";
            }
            else if (verbPhrase.adverb != null && verbPhrase.adverb != "")
            {
                verbPhraseCoda = " " + verbPhrase.adverb + verbPhraseCoda;
            }

            if (tense != Tense.NULL)
            {
                if(verbRules.present)
                {
                    if(tense == Tense.past)
                    {
                        PlaceAux(GrammaticalMeaning.past, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.past, ref aspectAffix);
                    }

                    if(tense == Tense.notFuture || tense == Tense.notPast || tense == Tense.present)
                    {
                        PlaceAux(GrammaticalMeaning.present, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.present, ref aspectAffix);
                    }

                    if(tense == Tense.future)
                    {
                        PlaceAux(GrammaticalMeaning.future, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.future, ref aspectAffix);
                    }
                }

                if(verbRules.notPast)
                {
                    if (tense == Tense.past)
                    {
                        PlaceAux(GrammaticalMeaning.past, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.past, ref aspectAffix);
                    }
                    else
                    {
                        PlaceAux(GrammaticalMeaning.notPast, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.notPast, ref aspectAffix);
                    }
                }

                if(verbRules.notFuture)
                {
                    if (tense == Tense.future)
                    {
                        PlaceAux(GrammaticalMeaning.future, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.future, ref aspectAffix);
                    }
                    else
                    {
                        PlaceAux(GrammaticalMeaning.notFuture, ref tenseAffix);
                        PlaceAffix(tenseAffix);

                        PlaceAuxAspect(GrammaticalMeaning.notFuture, ref aspectAffix);
                        PlaceAffix(aspectAffix);
                    }
                }
            }

            if (modality == Modality.indicative && verbRules.indicative)
            {
                PlaceAux(GrammaticalMeaning.indicative, ref modalityAffix);
                PlaceAffix(modalityAffix);
            }

            if (modality == Modality.conditional && verbRules.conditional)
            {
                PlaceAux(GrammaticalMeaning.conditional, ref modalityAffix);
                PlaceAffix(modalityAffix);
            }

            if (modality == Modality.obligative && verbRules.obligative)
            {
                PlaceAux(GrammaticalMeaning.obligative, ref modalityAffix);
                PlaceAffix(modalityAffix);
            }

            verbPhrase.symbol = verbPhraseOnset + verbPhraseNucleus + verbPhraseCoda;

            verbPhrase.symbol = string.Join(" ", verbPhrase.symbol.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            verbPhrase.symbol = verbPhrase.symbol.TrimStart();
            verbPhrase.symbol = verbPhrase.symbol.TrimEnd();

            Console.WriteLine("Verb phrase = " + verbPhrase.symbol);
            Console.WriteLine();

            return verbPhrase;

            void PlaceAux(GrammaticalMeaning gm, ref Affix affix)
            {
                Auxillary aux = auxillaries.Find(x => x.grammaticalMeanings.Contains(gm) == true);

                if (aux.symbol != "" && aux.symbol != null)
                {
                    if (nounPhraseRules.auxPlacementPre)
                    {
                        verbPhraseOnset += aux.symbol + " ";
                    }
                    else
                    {
                        verbPhraseCoda = " " + aux.symbol + verbPhraseCoda;
                    }
                }

                affix = affixes.Find(x => x.grammaticalMeanings.Contains(gm) == true);
            }

            void PlaceAuxAspect(GrammaticalMeaning gm, ref Affix affix)
            {
                Auxillary aux = new Auxillary();
                if (aspect != Aspect.NULL)
                {
                    if (aspect == Aspect.perfective && verbRules.perfective)
                    {
                        aux = auxillaries.Find(x => x.grammaticalMeanings.Contains(GrammaticalMeaning.perfective) == true && x.grammaticalMeanings.Contains(gm) == true);
                    }
                    else if (verbRules.continuous)
                    {
                        aux = auxillaries.Find(x => x.grammaticalMeanings.Contains(GrammaticalMeaning.continuous) == true && x.grammaticalMeanings.Contains(gm) == true);
                    }
                }

                if (aux.symbol != "" && aux.symbol != null)
                {
                    if (nounPhraseRules.auxPlacementPre)
                    {
                        verbPhraseOnset += aux.symbol + " ";
                    }
                    else
                    {
                        verbPhraseCoda = " " + aux.symbol + verbPhraseCoda;
                    }
                }

                if (aspect != Aspect.NULL && (verbRules.perfective || verbRules.continuous))
                {
                    if (aspect == Aspect.perfective && verbRules.perfective)
                    {
                        affix = affixes.Find(x => x.grammaticalMeanings.Contains(GrammaticalMeaning.perfective) == true && x.grammaticalMeanings.Contains(gm) == true);
                    }
                    else if (verbRules.continuous)
                    {
                        affix = affixes.Find(x => x.grammaticalMeanings.Contains(GrammaticalMeaning.continuous) == true && x.grammaticalMeanings.Contains(gm) == true);
                    }
                }
            }

            void PlaceAffix(Affix affix)
            {
                if (affix.symbol != "")
                {
                    if (affix.type == AffixType.prefix)
                    {
                        verbPhraseNucleus = affix.symbol + verbPhraseNucleus;
                    }

                    if (affix.type == AffixType.suffix)
                    {
                        verbPhraseNucleus += affix.symbol;
                    }
                }
            }
        }

        static Clause CreateClause(string conjunctionMeaning, string nominative, string accusative, string verbPhrase)
        {
            Clause clause = new Clause();

            Word conjunction = conjunctions.Find(x => x.meaning == conjunctionMeaning);

            if (conjunction.meaning != conjunctionMeaning)
            {
                CreateWord(conjunctionMeaning, WordType.conjunction, false);
                conjunction = conjunctions.Find(x => x.meaning == conjunctionMeaning);
            }

            clause.conjunction = conjunction.symbol;
            clause.verbPhrase = verbPhrase;
            clause.accusative = accusative;
            clause.nominative = nominative;

            if(conjunctionMeaning != null && conjunctionMeaning != "")
            {
                clause.symbol += conjunction.symbol + " ";
            }

            switch(wordOrder)
            {
                case WordOrder.SOV:
                    clause.symbol += clause.nominative + " ";
                    clause.symbol += clause.accusative + " ";
                    clause.symbol += clause.verbPhrase;
                    break;
                case WordOrder.SVO:
                    clause.symbol += clause.nominative + " ";
                    clause.symbol += clause.verbPhrase + " ";
                    clause.symbol += clause.accusative;
                    break;
                case WordOrder.OSV:
                    clause.symbol += clause.accusative + " ";
                    clause.symbol += clause.nominative + " ";
                    clause.symbol += clause.verbPhrase;
                    break;
                case WordOrder.OVS:
                    clause.symbol += clause.accusative + " ";
                    clause.symbol += clause.verbPhrase + " ";
                    clause.symbol += clause.nominative;
                    break;
                case WordOrder.VOS:
                    clause.symbol += clause.verbPhrase + " ";
                    clause.symbol += clause.accusative + " ";
                    clause.symbol += clause.nominative;
                    break;
                case WordOrder.VSO:
                    clause.symbol += clause.verbPhrase + " ";
                    clause.symbol += clause.nominative + " ";
                    clause.symbol += clause.accusative;
                    break;
            }

            clause.symbol = string.Join(" ", clause.symbol.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            clause.symbol = clause.symbol.TrimStart();
            clause.symbol = clause.symbol.TrimEnd();

            string firstChar = clause.symbol.Substring(0, 1);
            clause.symbol = clause.symbol.Remove(0, 1);

            firstChar = firstChar.ToUpper();
            clause.symbol = firstChar + clause.symbol + ".";

            Console.WriteLine(clause.symbol);
            Console.WriteLine();
            return clause;
        }

        //reading data
        static void ReadClauseData()
        {

        }
    }
}