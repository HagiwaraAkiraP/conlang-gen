using System;
using System.Collections.Generic;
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

    struct Node()
    {
        int id;
        string value = "";

        int parentID;
        List<int> childrenIDs = new List<int>();
    }

    struct SyllableTree()
    {
        bool onset; //is this rule about onsets?
        bool coda; //is this rule about codas?

        int id; 
        string value = "";

        List<Node> nodes = new List<Node>();
    };

    internal class Program
    {
        static int seed = 1;
        static Random random = new Random();
        //static Random random = new Random(seed); //defined seed

        static List<Consonant> consonantInventory = new List<Consonant>();
        static List<Vowel> vowelInventory = new List<Vowel>();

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

        static void Main()
        {
            Console.WriteLine("Hello World");

            CreateSoundInventory();
            CreateSyllableRules();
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

                globalVowelInventory[4].symbol = "u";
                globalVowelInventory[4].altSymbol = "oo";

                globalVowelInventory[5].symbol = "uh";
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
            int onsetLimit;
            int codaLimit;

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

                    Console.Write("not necessarily SSP ");
                }                

                List<Consonant> consonantsOfTypes = new List<Consonant>();
                if (SSP)
                {
                    int conType = (int)first.First().type;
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

                    Console.Write("consonant " + second[0].symbol);
                }
                else
                {
                    int typeNo = (int)first.First().type;
                    if (SSP)
                    {
                        typeNo = random.Next(1, typeNo + 1);
                    }

                    List<Consonant> consonantsOfType = consonantsOfTypes.FindAll(element => (int)element.type == typeNo);

                    foreach (Consonant con in consonantsOfType)
                    {
                        second.Add(con);
                    }

                    Console.Write("consonant of type " + second[0].type);
                }
            }
        }

        //morphology
        static void CreateWordCreationRules() //what rules govern word creation in this language?
        {
            //affixes - what kinds of morpheme affixes does this language use?

            //tenses - what tenses exist in this language and how are they conjugated?

            //cases - what cases exist in this language and how are they formed?

            //quantity - how is quantity indicated?

            //definiteness - does this language have definiteness and how is it indicated?

            //gender - does this language feature gender, if so how many and what does it effect?

            //verb agreement - what changes in verbs to make them agree in this language?

            //adjective agreement - what changes in adjectives to make them agree in this language?
        }

        static void CreateWord() //creates a word based on needs
        {

        }

        static void CreateNoun()
        {

        }

        static void CreateIrregularNoun()
        {

        }

        static void CreateVerb()
        {

        }

        static void CreateIrregularVerb()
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

        static void CreateFunctionalParticle() //for negative particles and articles right now ('a' and 'the')
        {

        }

        static void CreatePositional()
        {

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
