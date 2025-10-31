// See https://aka.ms/new-console-template for more information

var commonlyMisspelledWords = new List<string>
{
   "accommodate",
    "acknowledgment",
    "arguement",
    "apparently",
    "begining",
    "believe",
    "calendar",
    "category",
    "collectable",
    "column",
    "committed",
    "conscious",
    "definitely",
    "discipline",
    "embarrass",
    "environment",
    "existance",
    "febuary",
    "foreign",
    "grateful",
    "guarantee",
    "harass",
    "humorous",
    "immediately",
    "independent",
    "intelligence",
    "jewelry",
    "liaison",
    "maintenance",
    "millennium",
    "miniature",
    "mischievous",
    "neighbor",
    "noticeable",
    "occasionally", 
    "occurrence",
    "perseverance",
    "personnel",
    "playwright",
    "possession",
    "preferred",
    "privilege",
    "publicly",
    "questionnaire",
    "receipt",
    "recommend",
    "referred",
    "religious",
    "relevant",
    "rhythm",
    "schedule",
    "separate",
    "successful",
    "supersede",
    "tendency",
    "tomorrow",
    "tyranny",
    "vacuum",
    "weird",
    "withhold",
    "writing" 
};

Func<string, string, int> lev = null!;
lev = (a, b) =>
{
    if (b.Length == 0) return a.Length;
    if (a.Length == 0) return b.Length;
    if (a[0] == b[0]) return lev(a[1..], b[1..]);
    else
    {
        return 1 + Math.Min(
            Math.Min(
                lev(a[1..], b),
                lev(a, b[1..])
            ),
            lev(a[1..], b[1..])
        );
    }
};


Console.WriteLine("Type a hard word, like occurence");

var misspelled = Console.ReadLine();

var found = commonlyMisspelledWords.FirstOrDefault(word => lev(word, misspelled) < 3);

Console.WriteLine($"Did you mean {found}");