namespace DiscoverTheBahamas.Models;

public static class CultureCatalog
{
    public static readonly List<CultureTopic> All =
    [
        new("Junkanoo", "junkanoo", "/images/junkanoo.jpg", "Brief History of Junkanoo",
            "Junkanoo is a vibrant Bahamian festival that takes place on Boxing Day and New Year’s Day. It features elaborate costumes, energetic music, and lively street parades. The festival has its roots in the African heritage of the Bahamas and has evolved into a celebration of Bahamian culture and identity.",
            [
                new("African roots", "In the early 1800s, enslaved Africans in The Bahamas used a short Christmas break to celebrate traditions from home. The origins of the name remain debated, but music, movement and masquerade have endured across generations.", "/images/guides/african-roots.jpg", "An early Junkanoo street parade"),
                new("Inside the shack", "A group chooses a theme and builds a story around it. In workshops called shacks, experienced makers teach younger members to shape frames, paste strips of paper and balance a tall headpiece so its wearer can dance.", "/images/guides/inside-the-shack.webp", "Costumes taking shape in a Junkanoo workshop"),
                new("The rush", "Listen for the goatskin drums first. Cowbells lock into the beat, whistles signal changes and brass players carry the melody. On Nassau’s Bay Street, groups such as the Valley Boys and the Saxons compete through music, choreography and costume design.", "/images/guides/the-rush.jpg", "A Junkanoo group performing in the street"),
                new("The parade", "On Boxing Day and New Year’s Day, the streets fill with dancers, musicians and spectators. The rush is a spectacle of colour, sound and movement, with each group vying for the judges’ attention and the crowd’s cheers.", "/images/guides/the-parade.jpg", "Young performers at Junior Junkanoo"),
            ]),
        new("Bahamian Cuisine", "Bahamian Cuisine", "/images/cuisine.jpg", "10 Bahamian dishes you should try",
            "Just as the islands’ geography and history shape its culture, they also influence the food. The Bahamas’ location in the Atlantic Ocean and the Caribbean Sea means that seafood is abundant, while the islands’ colonial past has left a legacy of British and African culinary traditions. Here are 10 Bahamian dishes you should try.",
            [
                new("Conch salad", "A vendor chops conch, onion, tomato and sweet pepper to order. Lime, sour orange and hot pepper make each spoonful bright and sharp.", "/images/guides/conch-salad.jpg", "Conch salad with chopped vegetables and citrus"),
                new("Cracked conch", "The cook pounds the meat tender before battering and frying it. A squeeze of lime cuts through the crisp coating.", "/images/guides/cracked-conch.jpg", "Fried cracked conch"),
                new("Stewed fish", "Browning flour in oil gives the gravy its deep colour. For breakfast, try it with grits to catch every drop.", "/images/guides/stewed-fish.jpg", "Stewed fish in brown gravy"),
                new("Peas ’n’ rice", "Pigeon peas, thyme and tomato cook into the rice. Salt pork or bacon often gives this Sunday staple a smoky depth.", "/images/guides/peas-n-rice.jpg", "Pigeon peas cooked with rice"),
                new("Conch fritters", "Small pieces of conch and diced vegetables go into a seasoned batter. Break one open while the centre is still steaming and dip it in a tangy sauce.", "/images/guides/conch-fritters.jpg", "Bahamian conch fritters"),
                new("Bahamian macaroni", "Eggs and cheddar help this baked macaroni hold its shape. Look for a corner square with a browned crust and flecks of pepper.", "/images/guides/bahamian-macaroni.jpg", "A square of baked Bahamian macaroni"),
                new("Chicken souse", "Lime, allspice, onions and potatoes flavour a clear chicken broth. Tear off a piece of Johnny cake to soak it up.", "/images/guides/chicken-souse.jpg", "Chicken souse with lime"),
                new("Coconut tart", "A Bahamian coconut tart starts with a sweet dough and a filling of grated coconut cooked with sugar and a little spice. Strips of dough crisscross the top and turn golden in the oven.", "/images/guides/coconut-tart.jpg", "Bahamian coconut tart with a golden lattice crust"),
                new("Johnny cake", "This slightly sweet bread has a golden crust and a dense crumb. Try a warm wedge split open with butter.", "/images/guides/johnny-cake.webp", "Slices of Johnny cake"),
                new("Guava duff", "Guava is rolled into soft dough and steamed or boiled in a wrapping. Slices reveal a pink swirl under a generous spoonful of butter sauce.", "/images/guides/guava-duff.jpg", "A swirl of guava duff with sauce"),
            ]),
        new("Bahamian Music", "Bahamian Music", "/images/rake-and-scrape.jpg", "From the saw to the national anthem",
            "Music is a central part of Bahamian culture, with a rich history that reflects the islands’ diverse influences. From traditional instruments to contemporary sounds, Bahamian music continues to evolve.",
            [
                new("Rake-and-scrape", "A musician bends a handsaw and draws a metal object along its teeth. The changing curve alters the sound. Add a goatskin drum and accordion and you have a traditional accompaniment for dances such as the quadrille. Cat Island celebrates the style with an annual festival.", "/images/guides/rake-and-scrape.jpg", "Bahamian rake-and-scrape musicians with an accordion"),
                new("Goombay and the guitar", "Goombay takes its name from a drum. Listen to recordings by Bahamian guitarist Joseph Spence for a different way to carry rhythm. His thumb plays a bass line while his fingers pick out a tune, often answered by his own voice.", "/images/guides/goombay-and-the-guitar.jpg", "Joseph Spence playing guitar"),
                new("Junkanoo on record", "The band Baha Men brought the pulse of Junkanoo to international pop audiences. Compare a studio track with a live rush and listen for the short, repeating patterns the cowbells play against the drums.", "/images/guides/junkanoo-on-record.jpg", "Baha Men"),
                new("March On, Bahamaland", "As independence approached in 1973, a competition invited words for a national anthem. Educator Timothy Gibson won with his lyrics. The selection committee also recommended his music, so the same Bahamian wrote both parts of the anthem. Its marching rhythm carries a call to move forward together.", "/images/guides/march-on-bahamaland.jpg", "Timothy Gibson, composer of the national anthem"),
            ], ImageAlt: "Bahamian musicians playing guitar and drums together on the beach"),
        new("Holidays & Traditions", "traditions", "/images/traditions.jpg", "Important Events and Celebrations",
            "Many Bahamian holidays and traditions have deep historical roots, reflecting the islands’ rich cultural heritage. From public holidays to local customs, these events bring communities together to celebrate shared values and history.",
            [
                new("Majority Rule Day · 10 January", "The 1967 election marked a turning point in political representation for the Black majority. Commemorations recall the work of voters, labour organisers and campaigners for equal participation.", "/images/guides/majority-rule-day-10-january.jpg", "A crowd gathered during the majority rule era"),
                new("National Heroes Day · Second Monday in October", "The Bahamas honours people who have helped shape the nation. At the national honours ceremony, Bahamians are recognised for contributions ranging from education and public service to the arts and sport.", "/images/guides/national-heroes-day.jpg", "A Bahamian receiving an award at the national honours ceremony"),
                new("Independence Day · 10 July", "The Bahamas became independent from Britain in 1973. At the national celebration in Nassau, a countdown leads to the flag raising at midnight. Aquamarine, gold and black appear on homes and streets across the islands.", "/images/guides/independence-day-10-july.jpg", "The Bahamian flag at an independence celebration"),
                new("Emancipation Day · First Monday in August", "The holiday commemorates the abolition of slavery in the British Empire. In Fox Hill, Nassau, the wider festival brings families together for music, food and a separate Fox Hill Day tradition.", "/images/guides/emancipation-day-first-monday-in-august.jpg", "Emancipation festivities in Fox Hill"),
                new("Boxing Day · 26 December", "After Christmas dinner, spectators prepare for the early hours of the Junkanoo parade. Families cheer for favourite groups and compare costumes, then look forward to the next rush on New Year’s Day.", "/images/guides/boxing-day-26-december.webp", "Boxing Day Junkanoo performers"),
            ],
            SectionTitle: "Public Holidays",
            SecondTitle: "Bahamian Traditions",
            SecondEntries:
            [
                new("Junkanoo", "In neighbourhood shacks, generations work side by side to build costumes. On parade day, dancers carry those designs into the street to the sound of goatskin drums, whistles and cowbells.", "/images/guides/junkanoo.jpg", "Detailed Junkanoo costume and headdress"),
                new("Family Island regattas", "In George Town, Exuma, crews race traditional Bahamian sloops. Watch sailors slide out on long boards called pries to balance the boat as the wind fills the sail. On shore, stalls serve fish and fritters.", "/images/guides/family-island-regattas.webp", "Bahamian sloops racing at a regatta"),
                new("Straw plaiting", "Artisans dry palm leaves, cut them into narrow strips and weave them into long plaits. The plaits are stitched together to form baskets, hats and bags, often finished with colourful designs.", "/images/guides/straw-plaiting.jpg", "Hands weaving strips of straw"),
                new("Sunday dinner", "Many families gather for a generous meal after church. Peas ’n’ rice, baked macaroni and plantain often share the plate with chicken or fish, and everyone has a favourite way to make the macaroni.", "/images/guides/sunday-dinner.jpg", "Fish, macaroni and peas and rice on a Sunday dinner plate"),
                new("Rake-and-scrape dances", "An accordion carries the melody while a drum and a scraped handsaw keep time. At a quadrille, watch how partners change places and come back together in time with the music.", "/images/guides/rake-and-scrape-dances.webp", "Couples dancing a traditional quadrille"),
            ]),
    ];
}
