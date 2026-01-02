namespace Portal.Services
{
    public class GladosService
    {
        private readonly List<string> quotes;
        private readonly Random random;

        //Creates list of quotes that glados says
        public GladosService()
        {
            random = new Random();
            quotes = new List<string>()
            {
                "The cake is a lie.",
                "I'm going to kill you, and all the cake is gone.",
                "There was even going to be a party for you. A big party that all your friends were invited to. I invited your best friend, the Companion Cube. Of course, he couldn't come because you murdered him.",
                "Look at you, sailing through the air majestically, like an eagle... piloting a blimp.",
                "The Enrichment Center reminds you that the Weighted Companion Cube will never threaten to stab you and, in fact, cannot speak.",
                "Well done. Here are the test results: You are a horrible person. I'm serious, that's what it says: 'A horrible person.' We weren't even testing for that.",
                "Maybe you should marry that thing since you love it so much. Do you want to marry it? WELL I WON'T LET YOU!",
                "Didn't we have some fun though? Remember when the platform was sliding into the fire pit and I said 'Goodbye' and you were like 'NO WAY!' and then I was all 'We pretended we were going to murder you.' That was great."
            };
        }

        //Selects a quote from the list at random
        public string GetRandomQuote()
        {
            int index = random.Next(quotes.Count);
            return quotes[index];
        }
    }
}
