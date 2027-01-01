using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Wayc.Rules
{
    /// <summary>Where somebody is from: what people are called there, and what the passport looks like.</summary>
    public sealed class Country
    {
        /// <summary>What a person from there is.</summary>
        public string Nationality { get; }
        /// <summary>Three letters, as on the lines that machines read.</summary>
        public string Code { get; }
        /// <summary>As it says on the cover.</summary>
        public string Cover { get; }
        /// <summary>One of <see cref="Dyes"/>.</summary>
        public char CoverColour { get; }
        /// <summary>A simplified flag, three wide and two high. See <see cref="FlagShape"/>.</summary>
        public IReadOnlyList<FlagShape> Flag { get; }
        /// <summary>The colours of skin that most, but far from all, people there have.</summary>
        public int LightestSkin { get; }
        public int DarkestSkin { get; }
        /// <summary>How many have hair that is fair or red.</summary>
        public float FairHair { get; }
        public IReadOnlyList<string> Women { get; }
        public IReadOnlyList<string> Men { get; }
        private readonly string[] surnames;
        private readonly bool familyFirst;

        /// <summary>White, black, red, maroon, blue, navy, sky, green, yellow, orange, teal and brown.</summary>
        public const string Dyes = "wkrmbnsgyotu";

        private Country(string line)
        {
            string[] f = line.Split('|');
            if (f.Length != 10) throw new FormatException("Ten things are needed about " + f[0]);
            Nationality = f[0].TrimStart('*'); familyFirst = f[0][0] == '*';
            Code = f[1]; Cover = f[2]; CoverColour = f[3][0];
            Flag = f[4].Split(' ').Select(s => new FlagShape(s)).ToArray();
            LightestSkin = f[5][0] - '0'; DarkestSkin = f[5][1] - '0';
            FairHair = float.Parse(f[6], CultureInfo.InvariantCulture);
            string[] Words(string all) => all.Split(' ').Select(w => w.Replace('_', ' ')).ToArray();
            Women = Words(f[7]); Men = Words(f[8]); surnames = Words(f[9]);
        }

        /// <summary>How many different people could come from there.</summary>
        public int Names => (Women.Count + Men.Count) * surnames.Length;

        public string NameFor(SeededRandom random, bool woman)
        {
            IReadOnlyList<string> given = woman ? Women : Men;
            // Some surnames are not the same for her as for him.
            string[] family = surnames[random.Index(surnames.Length)].Split('/');
            string first = given[random.Index(given.Count)], last = family[woman ? family.Length - 1 : 0];
            return familyFirst ? last + " " + first : first + " " + last;
        }

        public static Country Random(SeededRandom random) => All[random.Index(All.Count)];

        /// <summary>The two lines at the bottom of a passport, that only machines enjoy.</summary>
        public string[] MachineLines(string name, string born, bool woman)
        {
            int gap = familyFirst ? name.IndexOf(' ') : name.LastIndexOf(' ');
            string one = gap < 0 ? name : name.Substring(0, gap), two = gap < 0 ? "" : name.Substring(gap + 1);
            string who = familyFirst ? Plain(one) + "<<" + Plain(two) : Plain(two) + "<<" + Plain(one);
            uint number = 2166136261;
            foreach (char c in name + born) number = (number ^ c) * 16777619;
            string digits = born.Replace("-", "");
            return new[] { Fill("P<" + Code + who), Fill($"{(char)('A' + number % 26)}{number / 26 % 10000000:0000000}<{number % 10}{Code}{digits.Substring(Math.Max(0, digits.Length - 6))}{(woman ? 'F' : 'M')}") };
        }

        private const int LineLength = 34;
        private static string Fill(string line) => line.Length > LineLength ? line.Substring(0, LineLength) : line.PadRight(LineLength, '<');

        private static string Plain(string name)
        {
            var plain = new StringBuilder();
            foreach (char c in name.Replace("ø", "o").Replace("Ø", "O").Replace("ð", "d").Replace("þ", "th").Replace("Þ", "Th").Replace("ß", "ss").Replace("æ", "ae").Replace("Æ", "Ae").Replace("ł", "l").Replace("Ł", "L").Replace("ı", "i").Normalize(NormalizationForm.FormD))
                if (c < 128 && char.IsLetter(c)) plain.Append(char.ToUpperInvariant(c));
                else if (c == ' ' || c == '-') plain.Append('<');
            return plain.ToString();
        }

        // Nationality (a star: family name first) | code | cover | its colour | flag | skin | fair hair | women | men | surnames (his/hers)
        public static readonly IReadOnlyList<Country> All = @"
Swedish|SWE|SVERIGE|m|b r0,.8,3,.4,y r.9,0,.4,2,y|02|.55|Anna Elin Maja Ingrid Karin Astrid Linnéa Ebba Birgitta Saga|Erik Lars Gustav Nils Oskar Anders Björn Axel Håkan Viggo|Andersson Lindström Bergqvist Nyström Sjöberg Holm Ekdahl Lundgren Öberg Söderlund
Norwegian|NOR|NORGE|r|r r0,.7,3,.6,w r.85,0,.6,2,w r0,.85,3,.3,n r1,0,.3,2,n|02|.55|Ingrid Solveig Kari Nora Silje Marit Hanne Tuva|Olav Lars Magnus Sindre Knut Håkon Eirik Trond|Hansen Berg Haugen Solberg Dahl Bakke Moen Strand Fjeld
Danish|DNK|DANMARK|m|r r0,.8,3,.4,w r.9,0,.4,2,w|02|.5|Mette Freja Kirsten Sofie Lone Inger Signe Bodil|Søren Jens Mads Rasmus Niels Kasper Torben Aksel|Jensen Nielsen Møller Rasmussen Kjær Bruun Holst Vestergaard
Finnish|FIN|SUOMI|m|w r0,.75,3,.5,b r.8,0,.5,2,b|02|.5|Aino Helmi Tuulikki Päivi Kaisa Venla Sanna Riitta|Mikko Juhani Eero Pekka Ville Antti Timo Onni|Korhonen Virtanen Mäkinen Nieminen Laine Heikkinen Koskela Järvi
Icelandic|ISL|ÍSLAND|n|b r0,.7,3,.6,w r.85,0,.6,2,w r0,.85,3,.3,r r1,0,.3,2,r|02|.5|Guðrún Katrín Sigríður Hildur Björk Ásta|Jón Ólafur Gunnar Einar Siggi Baldur|Jónsson/Jónsdóttir Gunnarsson/Gunnarsdóttir Einarsson/Einarsdóttir Ólafsson/Ólafsdóttir Magnússon/Magnúsdóttir
British|GBR|UNITED KINGDOM|n|n p0,0,.35,0,3,1.77,3,2,2.65,2,0,.23,w p3,0,2.65,0,0,1.77,0,2,.35,2,3,.23,w p0,0,.18,0,3,1.88,3,2,2.82,2,0,.12,r p3,0,2.82,0,0,1.88,0,2,.18,2,3,.12,r r1.2,0,.6,2,w r0,.7,3,.6,w r1.32,0,.36,2,r r0,.82,3,.36,r|06|.3|Margaret Chloe Priya Olivia Joan Gemma Aisha Beryl Imogen|Nigel Oliver Graham Tariq Clive Jamal Alfie Keith Rupert|Smith Patel Hughes Whittaker Okafor Campbell Thornbury Khan Jones Pemberton
Irish|IRL|ÉIRE|m|v:gwo|02|.45|Aoife Siobhán Niamh Ciara Maeve Orla|Seán Pádraig Conor Declan Eoin Fergus|Murphy O'Brien Kelly Byrne Gallagher Doyle Ó_Súilleabháin Walsh
Dutch|NLD|NEDERLAND|m|h:rwb|05|.45|Sanne Femke Anouk Marijke Lotte Fatima Roos|Jeroen Daan Pieter Sven Willem Bram Rachid|de_Vries van_Dijk Bakker Jansen Visser van_den_Berg Smit El_Amrani
Belgian|BEL|BELGIË BELGIQUE|m|v:kyr|05|.35|Marie Elke Charlotte Amélie Griet Nadia|Luc Wout Mathieu Bart Cédric Jef|Peeters Janssens Dubois Lambert Maes Claes Lejeune
German|DEU|DEUTSCHLAND|m|h:kry|05|.4|Heike Sabine Leonie Ayşe Ursula Greta Monika|Jürgen Klaus Lukas Stefan Uwe Emre Detlef|Müller Schmidt Schneider Yılmaz Weber Hoffmann Krüger Zimmermann Groß
Austrian|AUT|ÖSTERREICH|m|h:rwr|03|.35|Elisabeth Resi Lena Johanna Traudl|Franz Sepp Florian Wolfgang Matthias|Gruber Huber Pichler Steiner Moser Eder
Swiss|CHE|SCHWEIZ SUISSE|r|r r1.35,.4,.3,1.2,w r.9,.85,1.2,.3,w|04|.35|Heidi Ursina Chantal Nicole Vreni|Urs Beat Reto Fabrizio Yannick|Meier Keller Favre Bernasconi Zürcher Ammann
French|FRA|FRANCE|m|v:bwr|06|.2|Camille Amélie Brigitte Fatou Léa Yasmina Sylvie|Jean-Luc Pierre Mamadou Antoine Karim Thierry Hugo|Martin Dubois Lefèvre Diallo Moreau Benali Girard Petit Rousseau
Spanish|ESP|ESPAÑA|m|y r0,0,3,.5,r r0,1.5,3,.5,r c.95,1,.22,m|14|.1|Lucía Carmen Begoña Pilar Inés Marisol|Javier Paco Álvaro Ignacio Sergio Manolo|García Fernández Ruiz Ibáñez Navarro Iglesias Molina Vidal
Portuguese|PRT|PORTUGAL|m|r r0,0,1.2,2,g c1.2,1,.38,y c1.2,1,.2,w|15|.08|Beatriz Catarina Fátima Inês Graça Matilde|João Tiago Rui Nuno Duarte Joaquim|Silva Ferreira Carvalho Sousa Pereira Nogueira Lopes
Italian|ITA|ITALIA|m|v:gwr|14|.1|Giulia Francesca Chiara Ornella Lucrezia Nonna_Pina|Marco Giuseppe Luca Salvatore Matteo Enzo|Rossi Bianchi Esposito Ricci Colombo De_Luca Caruso Fontana
Greek|GRC|ΕΛΛΑΣ HELLAS|m|b r0,.22,3,.22,w r0,.67,3,.22,w r0,1.11,3,.22,w r0,1.56,3,.22,w r0,0,1.1,1.11,b r.45,0,.22,1.11,w r0,.45,1.1,.22,w|14|.05|Eleni Katerina Despina Sofia Ioanna|Yannis Kostas Dimitris Stavros Nikos|Papadopoulos/Papadopoulou Nikolaidis/Nikolaidou Georgiou Vlachos/Vlachou Angelopoulos/Angelopoulou
Polish|POL|POLSKA|m|h:wr|02|.35|Agnieszka Zofia Katarzyna Magda Halina|Krzysztof Piotr Marek Tomasz Janusz|Kowalski/Kowalska Nowak Wiśniewski/Wiśniewska Zieliński/Zielińska Wójcik Mazur
Czech|CZE|ČESKÁ REPUBLIKA|m|h:wr p0,0,1.4,1,0,2,b|02|.35|Tereza Jana Lenka Božena Eliška|Pavel Jiří Tomáš Honza Zdeněk|Novák/Nováková Svoboda/Svobodová Dvořák/Dvořáková Černý/Černá Procházka/Procházková
*Hungarian|HUN|MAGYARORSZÁG|m|h:rwg|03|.25|Zsófia Ildikó Katalin Réka Ágnes|Gábor László Attila Zoltán Bence|Nagy Kovács Tóth Szabó Horváth Kiss Varga
Croatian|HRV|HRVATSKA|n|h:rwb r1.25,.55,.5,.55,r r1.25,.55,.17,.18,w r1.58,.55,.17,.18,w r1.42,.73,.16,.18,w r1.25,.91,.17,.19,w r1.58,.91,.17,.19,w|03|.25|Ivana Marija Petra Dubravka Lana|Ivan Luka Ante Zvonimir Dražen|Horvat Kovačević Babić Marić Jurić Perković
Romanian|ROU|ROMÂNIA|m|v:byr|14|.1|Ioana Elena Andreea Mihaela Viorica|Andrei Mihai Radu Vasile Bogdan|Popescu Ionescu Dumitru Stan Munteanu Radu
Estonian|EST|EESTI|m|h:bkw|01|.6|Kadri Liis Triin Maarika|Jaan Tõnu Rein Kristjan|Tamm Saar Sepp Mägi Kask Rebane
Bulgarian|BGR|БЪЛГАРИЯ BULGARIA|m|h:wgr|13|.1|Desislava Radka Tsvetelina Milena Ivanka|Georgi Plamen Stoyan Krasimir Boyko|Dimitrov/Dimitrova Georgiev/Georgieva Stoyanov/Stoyanova Todorov/Todorova Kolev/Koleva Angelov/Angelova
Serbian|SRB|СРБИЈА SERBIA|m|h:rbw|03|.15|Milica Jelena Dragana Snežana Vesna|Nikola Dragan Miloš Zoran Goran|Jovanović Petrović Nikolić Stojanović Pavlović Ilić
Ukrainian|UKR|УКРАЇНА UKRAINE|n|h:by|02|.4|Oksana Iryna Olena Daryna Lesya|Taras Mykola Andriy Bohdan Oleksandr|Shevchenko Kovalenko Bondarenko Melnyk Tkachenko
Turkish|TUR|TÜRKİYE|m|r c1.1,1,.5,w c1.22,1,.4,r s1.72,1,.25,w|14|.08|Ayşe Zeynep Elif Emine Selin|Mehmet Emre Mustafa Cem Orhan|Yılmaz Demir Kaya Çelik Şahin Aydın Öztürk
American|USA|UNITED STATES|n|w r0,0,3,.154,r r0,.308,3,.154,r r0,.615,3,.154,r r0,.923,3,.154,r r0,1.231,3,.154,r r0,1.538,3,.154,r r0,1.846,3,.154,r r0,0,1.3,1.077,n s.25,.25,.13,w s.65,.25,.13,w s1.05,.25,.13,w s.45,.54,.13,w s.85,.54,.13,w s.25,.83,.13,w s.65,.83,.13,w s1.05,.83,.13,w|07|.25|Ashley Keisha Maria Brandi Jennifer Mei Destiny Barb|Chad DeShawn Carlos Brad Kevin Tyrone Hank Kenji|Johnson Washington Garcia Miller Nguyen Jefferson Kowalski Thompson Begay Lee
Canadian|CAN|CANADA|n|w r0,0,.75,2,r r2.25,0,.75,2,r p1.5,.35,1.62,.62,1.78,.54,1.72,.9,1.98,.74,1.95,.95,2.1,1.02,1.75,1.3,1.53,1.27,1.53,1.62,1.47,1.62,1.47,1.27,1.25,1.3,.9,1.02,1.05,.95,1.02,.74,1.28,.9,1.22,.54,1.38,.62,r|07|.3|Emily Chantal Harpreet Claire Siku Megan|Liam Étienne Gurpreet Doug Gordie Wei|Tremblay MacDonald Singh Roy Wilson Chen Leblanc Nanuq
Mexican|MEX|MÉXICO|g|v:gwr c1.5,1,.2,u|26|.03|Guadalupe Ximena Rosario Fernanda Itzel|José_Luis Alejandro Miguel Ramón Cuauhtémoc|Hernández González Ramírez Torres Flores Morales Xool
Cuban|CUB|CUBA|n|h:bwbwb p0,0,1.5,1,0,2,r s.48,1,.32,w|27|.04|Yusimí Odalys Yanelis Caridad|Yoel Reinaldo Osvaldo Ernesto|Pérez Valdés Rodríguez Montero Castellanos
Jamaican|JAM|JAMAICA|n|y p.25,0,2.75,0,1.5,.83,g p.25,2,2.75,2,1.5,1.17,g p0,.17,0,1.83,1.25,1,k p3,.17,3,1.83,1.75,1,k|47|.01|Shanice Marcia Tanisha Claudette|Delroy Winston Tyrell Desmond|Campbell Brown Williams Grant Clarke Gordon
Colombian|COL|COLOMBIA|m|y r0,1,3,.5,b r0,1.5,3,.5,r|16|.06|Valentina Marcela Luz Paola|Andrés Camilo Hernán Jairo|Gómez Restrepo Martínez Ospina Mosquera Cárdenas
Peruvian|PER|PERÚ|m|v:rwr|26|.02|Flor Milagros Nélida Killa|Wilmer Percy Inti Renzo|Quispe Mamani Huamán Flores Chávez Salazar
Brazilian|BRA|BRASIL|n|g p1.5,.2,2.75,1,1.5,1.8,.25,1,y c1.5,1,.48,n|07|.1|Juliana Beatriz Thaís Iracema Luana|Thiago Wellington Caio Edson Ronaldo|Silva Santos Oliveira Souza Yamamoto Nascimento Barbosa
Argentinian|ARG|ARGENTINA|n|h:sws c1.5,1,.2,y|14|.12|Florencia Agustina Mabel Rocío|Facundo Matías Hernán Lautaro|Fernández Romano Giménez Sosa Bianchi Acosta
Chilean|CHL|CHILE|m|h:wr r0,0,1,1,b s.5,.5,.3,w|14|.08|Constanza Javiera Ximena Rayén|Cristóbal Rodrigo Patricio Nahuel|Muñoz Rojas Díaz Soto Contreras Huenchumán
Moroccan|MAR|ROYAUME DU MAROC|g|r s1.5,1,.5,g s1.5,1,.28,r|25|.02|Fatima Khadija Salma Imane|Youssef Hamza Rachid Driss|Alaoui Bennani El_Fassi Idrissi Tazi
Egyptian|EGY|ARAB REPUBLIC OF EGYPT|g|h:rwk c1.5,1,.2,y|25|.01|Mona Nour Yasmine Heba|Ahmed Mahmoud Tarek Karim|Hassan Ibrahim Mansour El-Sayed Farouk Soliman
Nigerian|NGA|NIGERIA|g|v:gwg|57|0|Ngozi Chioma Funke Amina Folasade|Chinedu Emeka Tunde Musa Olumide|Okonkwo Adeyemi Balogun Eze Bello Okafor Ogunleye
Ghanaian|GHA|GHANA|n|h:ryg s1.5,1,.33,k|57|0|Akosua Abena Efua Adwoa|Kwame Kofi Yaw Kwabena|Mensah Owusu Boateng Asante Appiah
Ethiopian|ETH|ETHIOPIA|m|h:gyr c1.5,1,.45,b s1.5,1,.33,y|47|0|Tigist Selam Hiwot Makeda|Abebe Dawit Yonas Tesfaye|Bekele Tadesse Haile Girma Alemu
Kenyan|KEN|KENYA|n|k r0,.65,3,.7,w r0,.72,3,.56,r r0,1.35,3,.65,g p1.5,.3,1.78,1,1.5,1.7,1.22,1,r r1.47,.3,.06,1.4,w|57|0|Wanjiru Achieng Njeri Faith|Kipchoge Otieno Mwangi Brian|Kamau Odhiambo Kiprono Mutua Wafula
Tanzanian|TZA|TANZANIA|n|g p3,0,3,2,0,2,s p0,1.5,0,2,.75,2,3,.5,3,0,2.25,0,y p0,1.68,0,2,.48,2,3,.32,3,0,2.52,0,k|57|0|Neema Rehema Zawadi Asha|Juma Baraka Hamisi Emmanuel|Mushi Mwakyusa Massawe Kimaro Salum
South African|ZAF|SOUTH AFRICA|g|r r0,1,3,1,b p0,0,.3,0,1.35,.67,3,.67,3,1.33,1.35,1.33,.3,2,0,2,w p0,.1,1.3,.8,3,.8,3,1.2,1.3,1.2,0,1.9,g p0,.35,.95,1,0,1.65,y p0,.5,.75,1,0,1.5,k|07|.1|Thandiwe Lerato Annelie Naledi Priya|Sipho Pieter Themba Johan Bongani|Nkosi van_der_Merwe Dlamini Botha Naidoo Mokoena
Senegalese|SEN|SÉNÉGAL|g|v:gyr s1.5,1,.3,g|57|0|Aminata Fatou Awa Mariama|Ousmane Cheikh Ibrahima Moussa|Diop Ndiaye Fall Sow Sarr
Lebanese|LBN|LIBAN|n|w r0,0,3,.5,r r0,1.5,3,.5,r p1.5,.55,1.9,1.1,1.7,1.1,2,1.35,1.55,1.35,1.55,1.47,1.45,1.47,1.45,1.35,1,1.35,1.3,1.1,1.1,1.1,g|14|.04|Maya Rania Nadine Layal|Elie Ziad Fadi Karim|Haddad Khoury Nassar Saliba Mansour
Emirati|ARE|UNITED ARAB EMIRATES|n|h:gwk r0,0,.75,2,r|25|0|Maryam Shamma Hessa Noura|Rashid Khalid Saeed Hamad|Al_Mansoori Al_Suwaidi Al_Nuaimi Al_Ketbi
Iranian|IRN|IRAN|m|h:gwr c1.5,1,.16,r|14|.02|Shirin Leila Parisa Nasrin|Dariush Reza Farhad Kaveh|Hosseini Tehrani Rahimi Karimi Shirazi
Indian|IND|REPUBLIC OF INDIA|n|h:owg c1.5,1,.27,n c1.5,1,.2,w c1.5,1,.06,n|36|0|Priya Lakshmi Ananya Sunita Kavita|Rajesh Arjun Vikram Sanjay Suresh|Sharma Iyer Reddy Banerjee Kapoor Nair Chaudhary
Pakistani|PAK|PAKISTAN|g|g r0,0,.75,2,w c1.9,1,.52,w c2.04,.9,.44,g s2.15,.72,.2,w|25|.01|Ayesha Sana Zainab Bushra|Imran Bilal Usman Faisal|Khan Malik Ahmed Qureshi Butt Chaudhry
Bangladeshi|BGD|BANGLADESH|g|g c1.35,1,.58,r|35|0|Nusrat Farhana Shirin Ruma|Rafiq Tanvir Shakib Mizan|Rahman Hossain Chowdhury Akter Islam
Sri Lankan|LKA|SRI LANKA|n|y r.12,.15,.38,1.7,g r.5,.15,.38,1.7,o r1.02,.15,1.83,1.7,m c1.93,1,.38,y|36|0|Dilani Chamari Nirmala Kumari|Nuwan Chaminda Ruwan Lasith|Perera Fernando Silva Jayawardena Bandara
Nepali|NPL|NEPAL|u|w p.5,0,2.2,1.05,1.15,1.05,2.2,2,.5,2,n p.6,.18,1.9,.97,.95,.97,1.95,1.92,.6,1.92,r c.95,.72,.16,w c.95,1.55,.2,w|35|0|Sita Anjali Pema Gita|Bishnu Tenzing Ram Dorje|Sherpa Gurung Thapa Shrestha Tamang
Thai|THA|THAILAND|m|h:rwnnwr|24|0|Siriporn Malee Ploy Kanya|Somchai Nattapong Anan Chai|Srisuk Wongsakul Saetang Chaiyasit Boonmee
*Vietnamese|VNM|VIỆT NAM|g|r s1.5,1,.55,y|13|0|Linh Hương Mai Thảo|Minh Dũng Tuấn Hùng|Nguyễn Trần Lê Phạm Võ Đặng
Cambodian|KHM|CAMBODIA|n|b r0,.5,3,1,r r1.05,1.15,.9,.13,w r1.12,.85,.14,.35,w r1.43,.7,.14,.5,w r1.74,.85,.14,.35,w|35|0|Sophea Bopha Chanthy Srey|Sokha Vannak Dara Rithy|Sok Chea Keo Heng Chhim
Malaysian|MYS|MALAYSIA|r|h:rwrwrwrwrwrwrw r0,0,1.5,1.14,n c.55,.57,.38,y c.66,.57,.32,n s1.02,.57,.24,y|15|0|Nurul Siti Mei_Ling Kavitha|Ahmad Wei_Jie Faizal Ravi|Abdullah Tan Ismail Lim Subramaniam Hassan
Singaporean|SGP|SINGAPORE|r|h:rw c.55,.5,.35,w c.68,.5,.32,r s1,.5,.2,w|15|0|Hui_Min Nurul Priya Jasmine|Wei_Ming Hafiz Kumar Jun_Hao|Tan Lim Lee Ng Rahman Pillai
Indonesian|IDN|INDONESIA|t|h:rw|25|0|Dewi Putri Ayu Ratna|Budi Agus Wayan Joko|Santoso Wijaya Suharto_Putra Siregar Nasution Hartono
Filipino|PHL|PILIPINAS|m|h:br p0,0,1.7,1,0,2,w c.55,1,.24,y|25|0|Maricel Jocelyn Divina Girlie|Jun Rodel Jejomar Efren|Santos Reyes Cruz Bautista Dimaculangan Ocampo
*Chinese|CHN|CHINA|m|r s.5,.55,.35,y s1.05,.2,.12,y s1.25,.42,.12,y s1.25,.72,.12,y s1.05,.94,.12,y|03|0|Xiaoling Mei Yan Fang Lihua|Wei Jun Lei Qiang Haoran|Wang Li Zhang Liu Chen Yang Huang Zhou
Japanese|JPN|JAPAN|r|w c1.5,1,.6,r|03|0|Yuki Sakura Haruka Keiko Michiko|Hiroshi Takeshi Kenta Daiki Shinji|Sato Suzuki Takahashi Tanaka Watanabe Kobayashi Yamamoto
*South Korean|KOR|REPUBLIC OF KOREA|n|w c1.5,1,.5,b p1,1,1.02,.82,1.15,.62,1.5,.5,1.85,.62,1.98,.82,2,1,r c1.25,1,.25,r c1.75,1,.25,b r.45,.35,.35,.07,k r.45,.48,.35,.07,k r2.2,.35,.35,.07,k r2.2,.48,.35,.07,k r.45,1.45,.35,.07,k r.45,1.58,.35,.07,k r2.2,1.45,.35,.07,k r2.2,1.58,.35,.07,k|03|0|Ji-woo Seo-yeon Min-ji Hye-jin|Min-jun Ji-hoon Sung-ho Dong-hyun|Kim Lee Park Choi Jung Kang Yoon
Mongolian|MNG|MONGOLIA|n|v:rbr s.5,.55,.25,y r.3,1,.4,.6,y|14|0|Oyuna Sarnai Altantsetseg Naran|Bat Ganbold Temüjin Erdene|Batbayar Ganzorig Dorj Enkhbold
Australian|AUS|AUSTRALIA|n|n r0,.4,1.5,.2,w r.65,0,.2,1,w r0,.44,1.5,.12,r r.69,0,.12,1,r s.75,1.5,.28,w s2.25,.35,.16,w s2.6,.8,.16,w s1.9,.85,.16,w s2.25,1.6,.16,w|06|.3|Kylie Sheila Matilda Thuy Kirra|Bruce Shane Lachlan Jarrah Anh|Williams Nguyen O'Connor Taylor Papadakis Murray Singh
New Zealand|NZL|AOTEAROA NEW ZEALAND|k|n r0,.4,1.5,.2,w r.65,0,.2,1,w r0,.44,1.5,.12,r r.69,0,.12,1,r s2.25,.4,.17,r s2.65,.85,.17,r s1.9,.9,.17,r s2.25,1.6,.17,r|06|.28|Aroha Charlotte Ngaire Mele|Tane Hamish Wiremu Sione|Ngata Wilson Tūhoe McKenzie Tuilagi Harris
Fijian|FJI|FIJI|n|s r0,.4,1.5,.2,w r.65,0,.2,1,w r0,.44,1.5,.12,r r.69,0,.12,1,r p1.95,.6,2.65,.6,2.65,1.15,2.3,1.5,1.95,1.15,w r1.95,.6,.7,.2,r|46|0|Mereani Litia Salote Ana|Sitiveni Waisale Ratu_Joe Semi|Naidu Waqa Tuilau Prasad Bolatagici
Samoan|WSM|SAMOA|n|r r0,0,1.5,1,n s.75,.22,.14,w s.75,.8,.16,w s.45,.45,.14,w s1.05,.42,.14,w|35|0|Sina Lagi Tala|Malakai Tavita Afa|Leota Faleolo Tuiasosopo Lauina
".Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length > 0).Select(l => new Country(l)).ToArray();
    }
}
