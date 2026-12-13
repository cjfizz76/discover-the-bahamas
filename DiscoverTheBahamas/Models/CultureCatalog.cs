namespace DiscoverTheBahamas.Models;

public static class CultureCatalog
{
    public static readonly List<CultureTopic> All =
    [
        new("Junkanoo", "junkanoo", "/images/junkanoo.jpg", "Brief History of Junkanoo",
            "Held mainly on Boxing Day and New Year’s Day, Junkanoo is one of the ways Bahamians celebrate their African heritage through music, dance and costume making.",
            [
                new("African roots","Junkanoo was named after the African folk hero John Canoe. It was originally a way for enslaved Africans to celebrate their heritage during the christmas season through various forms of dance and instruments.", "/images/guides/african-roots.jpg"),
                new("Shacks", "A lot of what you see on Bay Street starts in what Bahamians call a shack. Members of each group build frames, and paste paper by hand to create thier visually stunning costumes.", "/images/guides/inside-the-shack.webp"),
                new("The Rush", " The flash of Junkanoo costumes and musical tones down the street is known as a rush. Goatskin drums, cowbells, whistles and brass instruments are the main instruments used.", "/images/guides/the-rush.jpg"),
                new("The Parade", " A Parade put groups such as the Valley Boys and Saxons at war where the better rushers stand victorious. For years it has been our main tradition sparking mass conversation and excitement across he nation every year.", "/images/guides/the-parade.jpg"),
            ], LinkText: "How Junkanoo began"),
        new("Bahamian Cuisine", "Bahamian Cuisine", "/images/cuisine.jpg", "10 Bahamian dishes you should try",
            "The islands connection to the Atlantic Ocean and African plus British influences creates a wide variety of diverse seafood and miscellaneous dishes. Here are 10 Bahamian dishes you should try on your next visit.",
            [
                new("Conch Salad", " Watching an amazing meal being  prepared right in from of yours eyes will always be a treat. Nothing tops a top class performance paired with a top class bowl filled to the brim with delicious conch, fruits and various delectible ingredients. ", "/images/guides/conch-salad.jpg"),
                new("Cracked Conch", "If conch salad isnt you style, try cracked conch. The meaty flesh of the conch is pounded until tender, then dipped in batter and fried until golden brown.", "/images/guides/cracked-conch.jpg"),
                new("Stew Fish", "Stew Fish is a common breakfest delicacy. The rich brown gravy in stew fish comes from browning flour in oil, while a serving of grits soaks it right up.", "/images/guides/stewed-fish.jpg"),
                new("Peas ’n’ Rice", " Slap pigeon peas with rice, tomatoes, thyme, and any meat of your choice and your left with a meal that will leave you begging for more. ", "/images/guides/peas-n-rice.jpg"),
                new("Conch Fritters", " Conch coated in well seasoned batter, fried to crispy perfection, and topped off with its own unique sauce is a sensation everyone should try atleast once.", "/images/guides/conch-fritters.jpg"),
                new("Bahamian Macaroni", " Bake a thick layer of chesse nto a tray of pasta along with some green peppers and you end up with an amazing dish you'll never forget.", "/images/guides/bahamian-macaroni.jpg"),
                new("Chicken souse", "Chicken souse is a light, peppery soup usually consisting of potatoes, onions, and allspice. Any Bahamian can pridefully boast about the taste of some good ol Chicken Souse in the morning.", "/images/guides/chicken-souse.jpg"),
                new("Coconut Tart", "Nothing beats the taste of Coconut Tart made with love from a family member or friend. Savory and Sweet grated coconut baked into soft and crispy delicious bread.", "/images/guides/folded-coconut-tart.jpg"),
                new("Johnny Cake", "Johnny cake is a slightly sweet bread, often served alongside souse or stew fish for breakfast. However, it is quite capable of its standalone taste pleasing your palate.", "/images/guides/johnny-cake.webp"),
                new("Guava Duff", "Guava duff gets its familiar swirl from rolling the fruit up in a soft dough. Once wrapped and boiled or steamed, the duff is sliced and served with a sweet butter sauce.", "/images/guides/guava-duff.jpg"),
            ], LinkText: "10 Bahamian dishes to try"),
        new("Bahamian Music", "Bahamian Music", "/images/rake-and-scrape.jpg", "From the saw to the national anthem",
            "Music is the soul of the Bahamian people. Every aspect of our lives is intertwined with out diverse and cultural significant music spanning across multiple generations.",
            [
                new("The Saw", "The saw is a musical instrument unique to The Bahamas. It’s played by scraping a metal object along the teeth of a handsaw, which produces a sound similar to a violin.", "/images/guides/the-saw.jpg"),
                new("The Accordion", "The accordion is another instrument that’s closely associated with Bahamian music. It’s often used in conjunction with the saw and the drum to create the distinctive sound of rake-and-scrape.", "/images/guides/the-accordion.jpg"),
                new("The Drum", "The drum specifially the goatskin drum is an essential part of Bahamian music, providing the rhythm for dances like the quadrille and Junkanoo.", "/images/guides/the-drum.jpg"),
                new("The National Anthem", "The national anthem of The Bahamas, 'March On, Bahamaland', was written by Bahamian educator Timothy Gibson. It was adopted in 1973 when The Bahamas gained Independence from Britain.", "/images/guides/the-national-anthem.jpg"),
            ],LinkText: "Bahamian music and musicians"),
        new("Holidays & Traditions", "traditions", "/images/traditions.jpg", "Important Events and Celebrations",
            "Traditions and Holidays celebrate events that shaped the Bahamian experience as a whole. From Independence day to the yearly Regattas, these events bring our families together for a time of celebration and reflection.",

            [
                new("Majority Rule Day ","On 10 January 1967, The Bahamas achieved majority rule. The holiday recognises the efforts of the many Bahamians who worked towards a government that represented the country’s Black majority.", "/images/guides/majority-rule-day-10-january.jpg"),
                new("National Heroes Day ","National Heroes Day honours Bahamians who have helped shape the country through teaching, sports and the arts. ", "/images/guides/national-heroes-day.jpg"),
                new("Independence Day ","The Bahamas gained its independence from Britain on 10 July 1973. It marked the beginning of a new era for the country.", "/images/guides/independence-day-10-july.jpg"),
                new("Emancipation Day ","Emancipation Day commemorates the abolition of slavery in the British Empire usually celebrated on the first Monday of August. In Fox Hill,the celebrations expand in to thecommunities own celebration known as Fox Hill Day.", "/images/guides/emancipation-day-first-monday-in-august.jpg"),
                new("Boxing Day "," December 26th marks the beginning of the post-Christmas festivities. Boxing day is usually a hotspot for Junkanoo rushes and leftover holiday fun leading directly into the New Year.", "/images/guides/boxing-day-26-december.webp"),
            ],
            SectionTitle: "Public Holidays",
            SecondTitle: "Bahamian Traditions",
            SecondEntries:
            [
                new("Junkanoo", "Junkanoo as a tradition typically run in the family or within communities. Children often learn to paste costumes alongside older relatives in the same shacks where their parents learnt to do it.", "/images/guides/junkanoo.jpg"),
                new("Family Island Regattas", "Sailing is an integral part of life in The Bahamas. Usually spent, singing, dancing, drinking and betting on which boat will win this year's festivities.", "/images/guides/family-island-regattas.webp"),
                new("Straw plaiting", " Most items found in the Straw Market are hand crafted by talented Bahamian locals. Some use machines while others prefer the traditional hand weaving method.", "/images/guides/straw-plaiting.jpg"),
                new("Sunday dinner", " Every Sunday most Bahamian Families get together for a hearty Bahamian meal, chatting about the various aspects of life their week made them endure.", "/images/guides/sunday-dinner.jpg"),
                new("Rake-and-scrape dances", "Rake-and-scrape dances are a vital part of Bahamian culture, often performed at social gatherings and celebrations.", "/images/guides/rake-and-scrape-dances.webp"),
            ], LinkText: "Public holidays and traditions"),
    ];
}
