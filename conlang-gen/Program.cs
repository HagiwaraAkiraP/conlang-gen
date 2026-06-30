using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;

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

    enum Pluralisation
    {
        singular,
        plural
    }

    enum Gender
    {
        neuter,
        epicene, //gender neutral
        feminine,
        masculine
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
        accustative
    }

    struct Consonant()
    {
        public string symbol = ""; //what symbol is used to represent this sound?
        public string pairSymbol = ""; //what is the voiced/less pair
        public bool voiced; //is this sound voiced or voiceless
        public int ID = -1; //important as some consonants use the same symbol
        public ConsonantType type;

        public float chance = 1.0f; //defaults to 100%, used to give a chance rarer sounds will be excluded
    };

    struct Vowel()
    {
        public string symbol = "";
        public string altSymbol = "";
    };

    struct VerbRules()
    {
        //tense
        public bool past = false;
        public bool notPast = false;
        public bool present = false;
        public bool future = false;
        public bool notFuture = false;

        //aspect
        public bool continuous = false; //progressive
        public bool perfective = false; //aorist

        //mood
        public bool indicative = true; //always true
        public bool conditional = false;

        //evidentiality
        public bool directKnowledge = false;
        public bool inferential = false;
        public bool hearsay = false;
    }

    struct NounRules()
    {
        //definiteness
        public bool definite = false;
        public bool indefinite = false;

        //pluralisation
        public bool dual = false;
        public bool plural = true; //always true

        //noun class (gender)
        public bool feminine = false;
        public bool masculine = false;
        public bool neuter = false;

        //cases
        public bool nominative = true; //always true
        public bool accusative = true; //always true
    }

    struct Pronoun()
    {
        public POV pov;
        public Pluralisation pluralType;
        public Gender gender;
    }


    struct Affix()
    {
        public AffixType type;
        public string symbol = "";

        public List<GrammaticalMeaning> grammaticalMeanings = new List<GrammaticalMeaning>();
    }

    struct Auxillary()
    {
        public string symbol = "";

        public List<GrammaticalMeaning> grammaticalMeanings = new List<GrammaticalMeaning>();
    }

    internal class Program
    {
        static int seed = 1;
        static Random random = new Random();
        //static Random random = new Random(seed); //defined seed

        static List<Consonant> consonantInventory = new List<Consonant>();
        static List<Vowel> vowelInventory = new List<Vowel>();

        static int onsetLimit;
        static int codaLimit;

        static List<Affix> affixes = new List<Affix>();
        static List<Auxillary> auxillaries = new List<Auxillary>();

        static VerbRules verbRules = new VerbRules();
        static NounRules nounRules = new NounRules();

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

        //
        static void Main()
        {
            Console.WriteLine("Hello World");

            //phonology
            CreateSoundInventory();
            CreateSyllableRules();
            CreatePhonotacticWordRules();

            //morphology & syntax
            CreateVerbRules();
            CreateNounRules();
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

            //choose a number of vowels (1 to 6)
            int noVowels = random.Next(1, 7);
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

                globalVowelInventory[4].symbol = "oo";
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

            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();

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
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (notPast && verbRules.notPast)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (notFuture && verbRules.notFuture)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (past)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAffix(meaning);
                    }
                }

                if (future)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.continuous);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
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
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (notPast && verbRules.notPast)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (notFuture && verbRules.notFuture)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (past)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }

                if (future)
                {
                    if (affix)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAuxillary(meaning);
                    }
                    else if (aux)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.future);
                        meaning.Add(GrammaticalMeaning.perfective);

                        CreateAffix(meaning);
                    }
                }
            }

            //mood and evidentiality cut for time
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
                    string symbol = CreateSyllable();
                    aux = false;
                    affix = true;

                    if (verbRules.past && verbRules.notPast)
                    {
                        bool pastPrefix = SetRuleRandom();

                        if (pastPrefix)
                        {
                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.past);
                            CreateAffix(meaning, symbol, AffixType.prefix);

                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.notPast);
                            CreateAffix(meaning, symbol, AffixType.suffix);
                        }
                        else
                        {
                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.past);
                            CreateAffix(meaning, symbol, AffixType.suffix);

                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.notPast);
                            CreateAffix(meaning, symbol, AffixType.prefix);

                        }
                    }
                    else if (verbRules.future && verbRules.notFuture)
                    {
                        bool futurePrefix = SetRuleRandom();

                        if (futurePrefix)
                        {
                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.future);
                            CreateAffix(meaning, symbol, AffixType.prefix);

                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.notFuture);
                            CreateAffix(meaning, symbol, AffixType.suffix);
                        }
                        else
                        {
                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.future);
                            CreateAffix(meaning, symbol, AffixType.suffix);

                            meaning.Clear();
                            meaning.Add(GrammaticalMeaning.notFuture);
                            CreateAffix(meaning, symbol, AffixType.prefix);
                        }
                    }
                }

                if (affix)
                {
                    if (verbRules.past)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        CreateAffix(meaning);
                    }

                    if (verbRules.notPast)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.notPast);
                        CreateAffix(meaning);
                    }

                    if (verbRules.future)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.future);
                        CreateAffix(meaning);
                    }

                    if (verbRules.notFuture)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.notFuture);
                        CreateAffix(meaning);
                    }

                    if (verbRules.present)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        CreateAffix(meaning);
                    }
                }
                else
                {
                    if (verbRules.past)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.past);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.notPast)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.notPast);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.future)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.future);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.notFuture)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.notFuture);
                        CreateAuxillary(meaning);
                    }

                    if (verbRules.present)
                    {
                        meaning.Clear();
                        meaning.Add(GrammaticalMeaning.present);
                        CreateAuxillary(meaning);
                    }
                }
            }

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

            List<GrammaticalMeaning> meaning = new List<GrammaticalMeaning>();

            if (nounRules.definite || nounRules.indefinite)
            {
                bool affix = false;
                bool aux = false;

                OneOrOther(ref affix, ref aux);

                if(nounRules.definite)
                {
                    meaning.Clear();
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
                    meaning.Clear();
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
                    meaning.Clear();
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
                    meaning.Clear();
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
                    meaning.Clear();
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
                    meaning.Clear();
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
                    symbol = CreateSyllable();
                    codaLimit = tempCoda;
                }
                else if (type == AffixType.suffix)
                {
                    onsetLimit = 0;
                    symbol = CreateSyllable();
                    onsetLimit = tempOnset;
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

        static void CreateNoun()
        {
            //gender
        }
        static void CreateVerb()
        {

        }

        static void CreateConjunction()
        {

        }

        static void CreateAdjective()
        {

        }

        static void CreateAdverb()
        {

        }

        static void CreatePositional()
        {

        }
        static void CreatePronoun()
        {
            //nominative


            //accusative


        }
        static void AddToLexicon() //adds a new word to the lexicon
        {

        }

        //syntax
        static void CreateVerbPhraseRules()
        {
            //where are adverbs?
        }

        static void CreateNounPhraseRules()
        {
            //where are adjectives?

            //prepositions vs post positions
        }

        static void CreateWordOrderRules()
        {

        }

        static void CreateClauseConnectionRules()
        {

        }

        static void CreateNounPhrase()
        {

        }

        static void CreateVerbPhrase()
        {

        }

        static void CreateClause()
        {

        }

        //reading data
        static void ReadClauseData()
        {

        }
    }
}