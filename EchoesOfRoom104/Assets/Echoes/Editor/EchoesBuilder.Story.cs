using UnityEngine;

namespace Echoes.EditorTools
{
    /// <summary>
    /// Содержание игры: предметы и все объекты сцен с текстами и головоломками.
    /// Каждый объект — это Hotspot, настройки пишутся через .With("поле", значение).
    /// </summary>
    public static partial class EchoesBuilder
    {
        // ---------- Предметы: id, название, описание, иконка, [с чем комбинировать, результат, текст] ----------

        private static string[][] ItemDefinitions() => new[]
        {
            new[] { "hairpin", "Hairpin", "Alya's hairpin with a red bead. She lost these everywhere. Where is she now?", "item_hairpin" },
            new[] { "diary_page", "Diary Page", "My handwriting: \"Alya turned 18 on the 12th of April. She uses 1204 for EVERYTHING. Her phone, her bike lock, even the bathroom cabinet. So predictable.\"", "item_diary_page" },
            new[] { "small_key", "Small Key", "A tiny key. Too small for a door. A drawer, maybe?", "item_small_key" },
            new[] { "room_key", "Room Key 104", "A heavy key with a wooden tag: 104.", "item_key" },
            new[] { "flashlight", "Flashlight", "It doesn't turn on. The battery slot is empty.", "item_flashlight", "batteries", "flashlight_on", "I put the batteries in. Click. Light!" },
            new[] { "batteries", "Batteries", "Two batteries. Still in the package.", "item_batteries", "flashlight", "flashlight_on", "I put the batteries in. Click. Light!" },
            new[] { "flashlight_on", "Working Flashlight", "A working flashlight. Enough for the darkest place here.", "item_flashlight_on" },
            new[] { "coin", "Coin", "A cold coin. Still wet from the ice.", "item_coin" },
            new[] { "key_103", "Key 103", "A key with a red tag: 103.", "item_key103" },
            new[] { "photo_left", "Torn Photo (left)", "A girl smiling at the camera. Me. The rest is torn away.", "item_photo_left", "photo_right", "photo_full", "The two halves fit together. Me... and Alya, in her red coat. We look happy." },
            new[] { "photo_right", "Torn Photo (right)", "Alya in her red coat. The edge is scratched, like by claws.", "item_photo_right", "photo_left", "photo_full", "The two halves fit together. Me... and Alya, in her red coat. We look happy." },
            new[] { "photo_full", "Family Photo", "Me and Alya last summer. She's hugging me. I'm pretending to be annoyed. I'll find you, Alya.", "item_photo_full" },
            new[] { "cassette", "Cassette \"OCT 12\"", "A video cassette. The label says OCT 12 in Dad's handwriting.", "item_cassette" },
        };

        // ---------- Главное меню ----------

        private static void BuildMainMenu()
        {
            Layer("Background", "Room104/room_bg", 0).color = new Color(0.55f, 0.5f, 0.5f);
            Layer("Overlay", "Room104/overlay_red", 1).color = new Color(1f, 1f, 1f, 0.7f);
            UIBuilder.BuildMainMenu();
        }

        // ---------- 1. Номер 104 ----------

        private static void BuildRoom104()
        {
            SceneSetup("Chapter I\n<size=40>Room 104</size>",
                "Where am I? This isn't my room... I don't remember coming here. Somewhere far away, something is beeping.");

            Layer("Background", "Room104/room_bg", 0);

            Spot("Bathroom Door", "Room104/bath_door", 1)
                .With("targetScene", "Bathroom");

            Spot("Window", "Room104/window", 2)
                .With("action", HotspotAction.Pickup).With("rewardItem", "diary_page").With("doneFlag", "got_diary")
                .With("actionText", "A page from my diary is stuck in the window frame. It's my handwriting... but I don't remember writing it.")
                .With("doneLines", new[] {
                    "The window is painted shut. From the outside.",
                    "Far away in the rain: two burning lights. They're watching the motel." });

            Spot("Portrait", "Room104/portrait", 3)
                .With("action", HotspotAction.UseItem).With("requiredItem", "photo_full").With("rewardItem", "cassette").With("doneFlag", "portrait_open")
                .With("lockedText", "A family portrait. Every face is scratched out... except mine. There's an empty spot in the frame, the size of a photo.")
                .With("actionText", "The photo fits perfectly. Click. The portrait swings open like a door... Scratched into the wall behind it: WINDOW - LAMP - BED - FACE. And a video cassette.")
                .With("doneLines", new[] {
                    "WINDOW - LAMP - BED - FACE. An order. Something is written on each of them now.",
                    "The faces are back on the portrait. All of them are looking at me." });

            Spot("Bed", "Room104/bed", 4)
                .With("action", HotspotAction.Pickup).With("rewardItem", "hairpin").With("doneFlag", "got_hairpin")
                .With("actionText", "Something sharp under the pillow... a hairpin with a red bead. It's Alya's. Alya was here. Where is she?")
                .With("doneLines", new[] {
                    "The sheets are still warm. I don't remember sleeping here.",
                    "Scratches on the headboard. Four long lines. Like claws." });

            Spot("Nightstand", "Room104/nightstand", 5)
                .With("action", HotspotAction.UseItem).With("requiredItem", "small_key").With("rewardItem", "flashlight").With("doneFlag", "got_flashlight")
                .With("lockedText", "The drawer is locked. There's a tiny keyhole.")
                .With("actionText", "The small key fits. Inside the drawer: a flashlight. It's dead. No batteries.")
                .With("doneLines", new[] {
                    "Someone carved \"104\" into the wood. Many, many times.",
                    "The empty drawer smells like a hospital." });
            Layer("Drawer Open", "Room104/drawer_open", 6).Visible("got_flashlight");

            Spot("Lamp", "Room104/lamp", 7,
                "The only warm light in this room.",
                "When the light flickers, I see two eyes in the window. When it's on, they're gone. He doesn't like light.",
                "When I was little, Alya left a lamp on for me every night. \"So the monsters can't come in.\"");

            Spot("Door 104", "Room104/door", 8)
                .With("action", HotspotAction.UseItem).With("requiredItem", "room_key").With("doneFlag", "door104_open").With("targetScene", "Corridor")
                .With("lockedText", "Locked from the outside. Someone locked me in. Was it him?")
                .With("actionText", "The key turns with a heavy click. The door is open.");

            FlickeringGlow("Lamp Glow", "Room104/lamp_glow", 20, new Vector2(5f, 10f));
            Dust(new Vector3(2.35f, -0.2f, 0f));
            Layer("Overlay Dark", "Room104/overlay_dark", 30).Visible("visited_Corridor", "portrait_open");
            Layer("Overlay Red", "Room104/overlay_red", 31).Visible("portrait_open");
        }

        // ---------- 2. Ванная ----------

        private static void BuildBathroom()
        {
            SceneSetup("The Bathroom",
                "The light here is cold. It hums... like a machine. Beep. Beep.");

            Layer("Background", "Bathroom/bath_bg", 0);

            Spot("Mirror", "Bathroom/mirror", 1,
                "Someone wrote in the fog on the mirror: WAKE UP.",
                "My reflection looks so pale. Like I haven't seen the sun in months.",
                "For a second, my reflection had two burning eyes. I blinked, and it was just me.");

            Spot("Sink", "Bathroom/sink", 2,
                "The water runs red for a second... then clear.",
                "Two toothbrushes in a cup. A pink one and a blue one. Mine and Alya's.");

            Spot("Bathtub", "Bathroom/bathtub", 3)
                .With("action", HotspotAction.UseItem).With("requiredItem", "hairpin").With("rewardItem", "small_key").With("doneFlag", "got_small_key")
                .With("lockedText", "Grey, cold water. Something small and shiny is stuck in the drain. I can't reach it with my fingers.")
                .With("actionText", "I bend the hairpin into a hook and fish it out... a small key!")
                .With("doneLines", new[] {
                    "I don't want to know how deep this water is.",
                    "There's a mark on the shower curtain. It looks like a hand." });

            Spot("Cabinet", "Bathroom/cabinet", 4)
                .With("action", HotspotAction.CodeLock).With("code", "1204").With("rewardItem", "room_key").With("doneFlag", "got_room_key")
                .With("actionText", "Click. The cabinet opens. Old pill bottles... and the key to Room 104!")
                .With("doneLines", new[] {
                    "Empty pill bottles. The labels are washed away.",
                    "Who keeps a room key in a bathroom cabinet?" });
            Layer("Cabinet Open", "Bathroom/cabinet_open", 5).Visible("got_room_key");

            Spot("Back to Room 104", "Bathroom/door", 6).With("targetScene", "Room104");
        }

        // ---------- 3. Коридор ----------

        private static void BuildCorridor()
        {
            SceneSetup("Chapter II\n<size=40>The Corridor</size>",
                "A corridor. It's too long... Somewhere in this motel is the one who took Alya. The man with burning eyes. I'll find him. And I'll make him pay.");

            Layer("Background", "Corridor/corridor_bg", 0);
            FlickeringGlow("Ceiling Light", "Corridor/light_glow", 1, new Vector2(1.5f, 4f));

            Spot("Dark Stairs", "Corridor/far_end", 2)
                .With("action", HotspotAction.UseItem).With("requiredItem", "flashlight_on").With("doneFlag", "corridor_lit").With("targetScene", "Lobby")
                .With("lockedText", "Pitch black. Two dots of light at the very end... his eyes. He's waiting for me. I need light.")
                .With("actionText", "The flashlight cuts through the dark. The eyes are gone. Only stairs going down... and an EXIT sign. I'm coming for you.");
            Layer("Darkness", "Corridor/darkness", 9).Visible(null, "corridor_lit");

            Spot("Room 101", "Corridor/door101", 4,
                "Room 101. A TV behind the door. A news voice: \"...the driver has still not been found...\"",
                "The same sentence. Again and again. \"...has still not been found...\"");

            Spot("Room 106", "Corridor/door106", 4,
                "Room 106. Silence.",
                "Someone on the other side is breathing. In the same rhythm as me. Exactly the same.");

            Spot("Room 103", "Corridor/door103", 5)
                .With("action", HotspotAction.UseItem).With("requiredItem", "key_103").With("rewardItem", "photo_left").With("doneFlag", "door103_open")
                .With("lockedText", "Room 103. A sign: \"Do not disturb\". Locked.")
                .With("actionText", "Key 103 fits. The room inside is empty and smells of rain. On the bed: half of a torn photo.")
                .With("doneLines", new[] {
                    "Room 103 is empty. Only the sound of rain.",
                    "Mom and Dad slept here that night. Dad left his car keys on the table. Why do I remember that?" });

            Spot("Room 105", "Corridor/door105", 5,
                "Room 105. Mom and Dad. \"The police called again. They want to talk to Mira.\"",
                "\"Not yet. She doesn't remember anything. Let her be.\"",
                "Why would the police want to talk to me? I'm the one looking for him.");

            Spot("Ice Machine", "Corridor/ice", 6)
                .With("action", HotspotAction.Pickup).With("rewardItem", "coin").With("doneFlag", "got_coin")
                .With("actionText", "Something glints in the ice... a coin! My fingers go numb.")
                .With("doneLines", new[] {
                    "The ice never melts here.",
                    "\"Mira, don't eat the ice, you'll get sick.\" Alya always said that." });

            Spot("Room 104", "Corridor/door104", 7).With("targetScene", "Room104");

            Spot("Vending Machine", "Corridor/vending", 8)
                .With("action", HotspotAction.UseItem).With("requiredItem", "coin").With("rewardItem", "batteries").With("doneFlag", "got_batteries")
                .With("lockedText", "Snacks and... batteries? Everything costs one coin. I don't have one.")
                .With("actionText", "The coin drops. Clunk. A pack of batteries falls out.")
                .With("doneLines", new[] {
                    "Alya's favorite chocolate bar. Sold out.",
                    "The machine hums. Hmmmm... beep. Beep." });
        }

        // ---------- 4. Ресепшн ----------

        private static void BuildLobby()
        {
            SceneSetup("Chapter III\n<size=40>Reception</size>",
                "The reception. Nobody's here. The storm outside sounds like it's been going on for months... 104 days.");

            Layer("Background", "Lobby/lobby_bg", 0);

            Spot("Stairs to the rooms", "Lobby/stairs", 1).With("targetScene", "Corridor");

            Spot("Clock", "Lobby/clock", 2,
                "The clock stopped at 1:04.",
                "Tick... no. It's not ticking. It's beeping.");

            Spot("Key Board", "Lobby/key_board", 3)
                .With("action", HotspotAction.Pickup).With("rewardItem", "key_103").With("doneFlag", "got_key103")
                .With("actionText", "Keys for every room... except 104. I take key 103, the one with the red tag.")
                .With("doneLines", new[] {
                    "Hook 104 is empty. Of course it is.",
                    "All the keys are here. Nobody ever checked out." });
            Layer("Key 103", "Lobby/key103", 4).Visible(null, "got_key103");

            Spot("TV", "Lobby/tv", 5)
                .With("action", HotspotAction.UseItem).With("requiredItem", "cassette").With("doneFlag", "watched_tape")
                .With("lockedText", "An old TV with a video player. Only static. It needs a tape.")
                .With("actionText", "The tape plays. It's us, here, in this motel. Alya laughs into the camera... then we're shouting. I scream: \"I wish you weren't my sister!\" I grab something from the table. Keys? I run out into the storm. The last frame: a red umbrella, running after me. Then two burning eyes.")
                .With("doneLines", new[] {
                    "The tape is over. Static again.",
                    "I said that to her. And then he came. He came for her because of me." });
            Layer("TV Memory", "Lobby/tv_on", 6).Visible("watched_tape");

            Spot("Reception Desk", "Lobby/desk", 7,
                "The reception desk. Dust everywhere, but the guestbook is open.",
                "A sign under the counter: \"Guests may stay as long as they need.\" 104 days is a long time.");

            Spot("Bell", "Lobby/bell", 8,
                "Ding. Nobody comes.",
                "Ding. The echo lasts too long. Like in a hospital hallway.");

            Spot("Guestbook", "Lobby/guestbook", 8,
                "The last entry: October 12. \"Room 104 - Mom, Dad, Alya, Mira.\" Weather: storm.",
                "Below, in my handwriting: \"HE TOOK HER. THE MAN WITH BURNING EYES.\"");

            Spot("Phone", "Lobby/phone", 8,
                "The phone is ringing. I pick up... Mom's voice: \"Mira, sweetheart. Talk to her. The doctors say she can hear you.\"",
                "Talk to who? Alya? Mom! Where is she?!",
                "Only static now. And a beep. Beep. Beep.");

            Spot("Newspaper", "Lobby/newspaper", 3,
                "A newspaper clipping: \"HIT-AND-RUN ON ROUTE 9. Girl, 18, in a coma. The driver fled the scene.\"",
                "Someone circled the word \"driver\" in red. Many times.",
                "\"Witnesses saw a car with no lights on... until the very last second.\"");

            Spot("Sofa", "Lobby/sofa", 9)
                .With("action", HotspotAction.Pickup).With("rewardItem", "photo_right").With("doneFlag", "got_photo_right")
                .With("actionText", "Between the cushions: half of a torn photo. Someone in a red coat.")
                .With("doneLines", new[] {
                    "The sofa still has the shape of someone who waited here all night." });

            Spot("Front Door", "Lobby/front_door", 10)
                .With("action", HotspotAction.CodeLock).With("code", "2794").With("doneFlag", "front_door_open").With("targetScene", "Memory")
                .With("requiredFlag", "watched_tape")
                .With("notReadyText", "The front door is chained, with a code lock. He's out there, I can feel it. I'm not ready yet. I need to know what happened that night.")
                .With("actionText", "The lock opens and the chain falls. Outside: rain, darkness... and him. Good. I'm not afraid anymore.");
            Layer("Chain", "Lobby/chain", 11).Visible(null, "front_door_open");
        }

        // ---------- 5. Воспоминание (ночная дорога) ----------

        private static void BuildMemory()
        {
            SceneSetup("Chapter IV\n<size=40>That Night</size>",
                "This road. This is where he took her. I have to remember everything, step by step. Where was Alya first?",
                Sounds.Rain);

            Layer("Background", "Memory/memory_bg", 0);

            Spot("Bus Stop", "Memory/bus_stop", 1,
                "The bus stop. Alya ran here first, under the roof, waving at me. Shouting my name. \"Mira! Stop!\"");
            Spot("Streetlight", "Memory/streetlight", 2,
                "The streetlight blinks. Beep. Beep. Beep. Like a heart monitor.")
                .With("clickSound", Sounds.Heartbeat);
            Spot("Headlights", "Memory/headlights", 3,
                "Two burning eyes in the rain. The Lantern Man. He's here. He's coming right at her.");
            Spot("Footprints", "Memory/footprints", 4,
                "Her footprints in the puddles. She stepped onto the road. Right in front of the lights. She wanted to stop... what?");
            Spot("Red Umbrella", "Memory/umbrella", 5,
                "Her red umbrella flew up into the air. I remember the sound. Brakes. Too late.");

            new GameObject("Memory Puzzle").AddComponent<SequencePuzzle>()
                .With("order", new[] { "Bus Stop", "Footprints", "Red Umbrella", "Headlights" })
                .With("doneFlag", "memory_done")
                .With("successText", "The burning eyes... are headlights. Dad's car. Dad's keys in my hand. Rain on the windshield, I couldn't see anything, I was crying... And I was the one behind the wheel. There is no Lantern Man. There never was. It was me. ...There's a light on the road.")
                .With("failText", "No... that's not how it happened. From the beginning. Where was Alya first?");

            Spot("The Light", "Memory/light", 30).With("targetScene", "Hospital").Visible("memory_done");
            Rain();
        }

        // ---------- 6. Больница (финал) ----------

        private static void BuildHospital()
        {
            SceneSetup("Day 104",
                "White light. Beeping. Hospital room 104... I know this room. I sit here every day.",
                Sounds.Ambient, 1.15f);

            Layer("Background", "Hospital/hospital_bg", 0);
            Spot("Calendar", "Hospital/calendar", 1,
                "A sign in my handwriting: \"DAY 104 - still here. M.\"",
                "I've crossed out every single day.");
            Spot("Window", "Hospital/window", 2,
                "Outside, a streetlight. The same one. Blink. Blink.");
            Spot("Heart Monitor", "Hospital/monitor", 3,
                "Alya's heart monitor. Beep. Beep. The sound that followed me through the whole motel.")
                .With("clickSound", Sounds.Heartbeat);
            FlickeringGlow("Monitor Glow", "Hospital/monitor_glow", 4, new Vector2(2f, 5f));
            Spot("Door", "Hospital/door", 5,
                "Room 104. Of course it was.",
                "The police are waiting in the hallway. I'll tell them everything. After.");
            Spot("Flowers", "Hospital/flowers", 6,
                "Flowers I bring every day. And my note: \"I'm sorry. I'm so sorry. Please wake up. - M.\"");
            Spot("Red Coat", "Hospital/chair", 8,
                "Alya's red coat on the back of the chair. I've been wearing it for 104 days.",
                "It still smells like her. Like rain.");
            Spot("Alya", "Hospital/bed", 7)
                .With("action", HotspotAction.Finish)
                .With("actionText", "Alya. Turned away to the wall, only her hair on the pillow. Tubes, the beeping. \"I found the monster, Alya,\" I whisper. \"The man with burning eyes. It was me. I'm sorry. I'm still here. I'll be here tomorrow too.\" ...Her finger moves.");
        }
    }
}
