using ChatbotAPI.Models;

namespace ChatbotAPI.Services
{
    public interface IChatbotService
    {
        ChatResponse ProcessMessage(ChatRequest request);
    }

    public class ChatbotService : IChatbotService
    {
        private readonly Dictionary<string, TopicData> _topicDatabase;
        private readonly Random _random = new();

        public ChatbotService()
        {
            _topicDatabase = InitializeTopicDatabase();
        }

        public ChatResponse ProcessMessage(ChatRequest request)
        {
            var userMessage = request.Message.ToLower().Trim();
            var currentTopic = request.Topic ?? DetectTopic(userMessage);

            // Check if user is asking about a new topic
            var detectedTopic = DetectTopic(userMessage);
            if (!string.IsNullOrEmpty(detectedTopic) && detectedTopic != currentTopic)
            {
                currentTopic = detectedTopic;
            }

            // Generate response based on topic and message
            var response = GenerateResponse(userMessage, currentTopic, request.ConversationHistory);
            var followUpQuestion = GenerateFollowUpQuestion(currentTopic);

            return new ChatResponse
            {
                Response = response,
                FollowUpQuestion = followUpQuestion,
                CurrentTopic = currentTopic
            };
        }

        private string DetectTopic(string message)
        {
            var topicKeywords = new Dictionary<string, string[]>
            {
                { "technology", new[] { "technology", "tech", "computer", "software", "programming", "ai", "artificial intelligence", "machine learning", "coding", "developer", "app", "internet", "digital" } },
                { "science", new[] { "science", "physics", "chemistry", "biology", "experiment", "research", "scientist", "discovery", "theory", "atom", "molecule", "evolution" } },
                { "history", new[] { "history", "historical", "ancient", "war", "civilization", "empire", "king", "queen", "revolution", "century", "medieval", "renaissance" } },
                { "sports", new[] { "sports", "football", "cricket", "basketball", "tennis", "soccer", "game", "player", "team", "match", "tournament", "championship", "olympics" } },
                { "music", new[] { "music", "song", "singer", "band", "guitar", "piano", "concert", "album", "melody", "rhythm", "genre", "rock", "pop", "classical" } },
                { "movies", new[] { "movie", "film", "actor", "actress", "director", "cinema", "hollywood", "bollywood", "oscar", "scene", "screenplay", "documentary" } },
                { "food", new[] { "food", "cooking", "recipe", "cuisine", "restaurant", "chef", "dish", "ingredient", "meal", "breakfast", "lunch", "dinner", "delicious" } },
                { "travel", new[] { "travel", "trip", "vacation", "tourist", "destination", "country", "city", "flight", "hotel", "adventure", "explore", "journey" } },
                { "health", new[] { "health", "fitness", "exercise", "diet", "nutrition", "wellness", "medical", "doctor", "hospital", "disease", "medicine", "healthy" } },
                { "books", new[] { "book", "reading", "author", "novel", "story", "literature", "fiction", "non-fiction", "library", "chapter", "publish", "writer" } }
            };

            foreach (var topic in topicKeywords)
            {
                if (topic.Value.Any(keyword => message.Contains(keyword)))
                {
                    return topic.Key;
                }
            }

            return "general";
        }

        private string GenerateResponse(string message, string topic, List<ChatMessage> history)
        {
            // Check for greetings
            if (IsGreeting(message))
            {
                return GetGreetingResponse();
            }

            // Check for topic change request
            if (message.Contains("talk about") || message.Contains("discuss") || message.Contains("tell me about"))
            {
                return GetTopicIntroduction(topic);
            }

            // Check if it's a question
            if (message.Contains("?") || message.StartsWith("what") || message.StartsWith("why") || 
                message.StartsWith("how") || message.StartsWith("when") || message.StartsWith("where") ||
                message.StartsWith("who") || message.StartsWith("which"))
            {
                return AnswerQuestion(message, topic);
            }

            // Check if user is answering a question
            if (history.Count > 0 && history.Last().Role == "assistant" && history.Last().Content.Contains("?"))
            {
                return AcknowledgeAnswer(message, topic);
            }

            // Default conversational response
            return GetConversationalResponse(topic);
        }

        private bool IsGreeting(string message)
        {
            var greetings = new[] { "hi", "hello", "hey", "good morning", "good afternoon", "good evening", "howdy", "greetings" };
            return greetings.Any(g => message.Contains(g));
        }

        private string GetGreetingResponse()
        {
            var responses = new[]
            {
                "Hello! I'm your friendly chatbot. I can discuss various topics with you including technology, science, history, sports, music, movies, food, travel, health, and books. What would you like to talk about?",
                "Hi there! Great to meet you! I'm here to have interesting conversations on any topic you'd like. What interests you today?",
                "Hey! Welcome! I love discussing different topics and learning from our conversations. What subject catches your interest?"
            };
            return responses[_random.Next(responses.Length)];
        }

        private string GetTopicIntroduction(string topic)
        {
            if (_topicDatabase.TryGetValue(topic, out var topicData))
            {
                return topicData.Introduction;
            }
            return "That's an interesting topic! I'd love to explore it with you. What specific aspect would you like to discuss?";
        }

        private string AnswerQuestion(string question, string topic)
        {
            if (_topicDatabase.TryGetValue(topic, out var topicData))
            {
                // Find relevant fact based on keywords in question
                var relevantFact = topicData.Facts.FirstOrDefault(f => 
                    question.Split(' ').Any(word => f.ToLower().Contains(word) && word.Length > 3));
                
                if (relevantFact != null)
                {
                    return relevantFact;
                }
                
                // Return a random fact if no specific match
                return topicData.Facts[_random.Next(topicData.Facts.Count)];
            }

            return "That's a great question! While I may not have all the specific details, I'd love to explore this topic together. Could you tell me more about what you'd like to know?";
        }

        private string AcknowledgeAnswer(string answer, string topic)
        {
            var acknowledgments = new[]
            {
                $"Interesting perspective! {GetRandomFact(topic)}",
                $"That's a thoughtful answer! Here's something related: {GetRandomFact(topic)}",
                $"Great point! Did you know that {GetRandomFact(topic)}",
                $"I appreciate your insight! Speaking of {topic}, {GetRandomFact(topic)}"
            };
            return acknowledgments[_random.Next(acknowledgments.Length)];
        }

        private string GetConversationalResponse(string topic)
        {
            var responses = new[]
            {
                $"That's interesting! {GetRandomFact(topic)}",
                $"I find {topic} fascinating. {GetRandomFact(topic)}",
                $"Great topic! Here's something you might find interesting: {GetRandomFact(topic)}"
            };
            return responses[_random.Next(responses.Length)];
        }

        private string GetRandomFact(string topic)
        {
            if (_topicDatabase.TryGetValue(topic, out var topicData) && topicData.Facts.Count > 0)
            {
                return topicData.Facts[_random.Next(topicData.Facts.Count)];
            }
            return "There's always something new to learn!";
        }

        private string GenerateFollowUpQuestion(string topic)
        {
            if (_topicDatabase.TryGetValue(topic, out var topicData) && topicData.Questions.Count > 0)
            {
                return topicData.Questions[_random.Next(topicData.Questions.Count)];
            }

            var generalQuestions = new[]
            {
                "What aspect of this topic interests you the most?",
                "Have you had any personal experiences related to this?",
                "What's your opinion on this subject?",
                "Is there something specific you'd like to know more about?"
            };
            return generalQuestions[_random.Next(generalQuestions.Length)];
        }

        private Dictionary<string, TopicData> InitializeTopicDatabase()
        {
            return new Dictionary<string, TopicData>
            {
                ["technology"] = new TopicData
                {
                    Introduction = "Technology is transforming our world at an incredible pace! From AI to quantum computing, there's so much to explore. What aspect of technology fascinates you?",
                    Facts = new List<string>
                    {
                        "The first computer programmer was Ada Lovelace, who wrote algorithms for Charles Babbage's Analytical Engine in the 1840s.",
                        "The internet was originally called ARPANET and was created by the US Department of Defense in 1969.",
                        "Moore's Law predicted that the number of transistors on a microchip would double every two years, and it held true for decades.",
                        "The first smartphone was IBM's Simon, released in 1994, predating the iPhone by 13 years.",
                        "Artificial Intelligence can now write code, create art, compose music, and even pass medical licensing exams.",
                        "Quantum computers can potentially solve certain problems millions of times faster than classical computers.",
                        "The cloud computing market is worth over $500 billion and continues to grow rapidly.",
                        "5G technology can theoretically reach speeds of up to 20 Gbps, 100 times faster than 4G."
                    },
                    Questions = new List<string>
                    {
                        "What technology do you think will have the biggest impact in the next decade?",
                        "Do you think AI will eventually surpass human intelligence?",
                        "How has technology changed your daily life?",
                        "What's your favorite programming language or tech tool?",
                        "Are you concerned about privacy in the digital age?"
                    }
                },
                ["science"] = new TopicData
                {
                    Introduction = "Science helps us understand the universe from the tiniest particles to the vast cosmos! What area of science would you like to explore?",
                    Facts = new List<string>
                    {
                        "A teaspoon of a neutron star would weigh about 6 billion tons on Earth.",
                        "Humans share about 60% of their DNA with bananas.",
                        "Light from the Sun takes about 8 minutes and 20 seconds to reach Earth.",
                        "The human brain contains approximately 86 billion neurons.",
                        "Water can exist in three states simultaneously at the 'triple point' - 0.01°C and 611.73 pascals.",
                        "The observable universe contains an estimated 2 trillion galaxies.",
                        "Octopuses have three hearts and blue blood.",
                        "A day on Venus is longer than its year - it takes 243 Earth days to rotate once but only 225 days to orbit the Sun."
                    },
                    Questions = new List<string>
                    {
                        "What scientific discovery do you find most fascinating?",
                        "Do you think we'll find extraterrestrial life in our lifetime?",
                        "What area of science do you think needs more research funding?",
                        "Have you ever conducted any experiments yourself?",
                        "What scientific mystery would you most like to see solved?"
                    }
                },
                ["history"] = new TopicData
                {
                    Introduction = "History is full of fascinating stories, remarkable people, and lessons for the future! Which era or civilization interests you?",
                    Facts = new List<string>
                    {
                        "The Great Wall of China is not visible from space with the naked eye, contrary to popular belief.",
                        "Cleopatra lived closer in time to the Moon landing than to the construction of the Great Pyramid.",
                        "The shortest war in history was between Britain and Zanzibar in 1896, lasting only 38-45 minutes.",
                        "Ancient Romans used urine as mouthwash because of its ammonia content.",
                        "The Library of Alexandria, one of the largest libraries of the ancient world, was gradually destroyed over several centuries.",
                        "Vikings used to give kittens to new brides as essential household gifts.",
                        "Oxford University is older than the Aztec Empire.",
                        "Napoleon wasn't actually short - at 5'7\", he was average height for his time."
                    },
                    Questions = new List<string>
                    {
                        "If you could witness any historical event, which would you choose?",
                        "Which historical figure do you admire the most?",
                        "Do you think history repeats itself?",
                        "What period of history would you like to have lived in?",
                        "What historical misconception surprised you the most when you learned the truth?"
                    }
                },
                ["sports"] = new TopicData
                {
                    Introduction = "Sports bring people together and showcase incredible human achievement! What's your favorite sport or team?",
                    Facts = new List<string>
                    {
                        "The Olympics were originally held in ancient Greece from 776 BC to 393 AD.",
                        "A regulation golf ball has 336 dimples.",
                        "The fastest recorded tennis serve was 163.7 mph by Sam Groth.",
                        "Cricket is the second most popular sport in the world with over 2.5 billion fans.",
                        "Michael Phelps has won more Olympic gold medals (23) than most countries.",
                        "The FIFA World Cup is the most-watched sporting event, with over 3.5 billion viewers.",
                        "Basketball was invented by James Naismith in 1891 using a peach basket.",
                        "Usain Bolt's top speed was recorded at 27.8 mph during his 100m world record run."
                    },
                    Questions = new List<string>
                    {
                        "What's your favorite sport to watch or play?",
                        "Who do you consider the greatest athlete of all time?",
                        "Do you prefer team sports or individual sports?",
                        "Have you ever attended a major sporting event?",
                        "What sport would you like to try that you haven't yet?"
                    }
                },
                ["music"] = new TopicData
                {
                    Introduction = "Music is a universal language that connects people across cultures! What kind of music do you enjoy?",
                    Facts = new List<string>
                    {
                        "The world's oldest known musical instrument is a 40,000-year-old flute made from bird bone.",
                        "Listening to music releases dopamine, the same chemical released when eating chocolate or falling in love.",
                        "The Beatles hold the record for most number-one hits on the Billboard Hot 100 with 20 songs.",
                        "Mozart composed his first symphony at age 8.",
                        "Spotify has over 100 million tracks available for streaming.",
                        "The longest officially released song is 'The Rise and Fall of Bossanova' at over 13 hours.",
                        "Vinyl records are making a comeback, with sales increasing every year since 2006.",
                        "The human voice is considered the oldest musical instrument."
                    },
                    Questions = new List<string>
                    {
                        "What's your favorite music genre?",
                        "Do you play any musical instruments?",
                        "What song always puts you in a good mood?",
                        "Have you been to any memorable concerts?",
                        "Who is your favorite artist or band?"
                    }
                },
                ["movies"] = new TopicData
                {
                    Introduction = "Cinema is a powerful art form that tells stories and evokes emotions! What kind of movies do you enjoy?",
                    Facts = new List<string>
                    {
                        "The first feature-length film was 'The Story of the Kelly Gang' from Australia in 1906.",
                        "Avatar (2009) held the record for highest-grossing film for over a decade.",
                        "The Wilhelm Scream is a stock sound effect used in over 400 films.",
                        "Pixar's 'Toy Story' (1995) was the first fully computer-animated feature film.",
                        "The Lord of the Rings trilogy won 17 Academy Awards.",
                        "India's Bollywood produces more films annually than Hollywood.",
                        "The longest movie ever made is 'Logistics' at 857 hours (over 35 days).",
                        "Charlie Chaplin once entered a Charlie Chaplin look-alike contest and came in third."
                    },
                    Questions = new List<string>
                    {
                        "What's your all-time favorite movie?",
                        "Do you prefer watching movies at home or in theaters?",
                        "Who is your favorite actor or director?",
                        "What movie genre do you enjoy the most?",
                        "Is there a movie that changed your perspective on something?"
                    }
                },
                ["food"] = new TopicData
                {
                    Introduction = "Food is not just sustenance - it's culture, art, and pleasure! What cuisines do you enjoy?",
                    Facts = new List<string>
                    {
                        "Honey never spoils - archaeologists have found 3000-year-old honey in Egyptian tombs that was still edible.",
                        "The world's most expensive pizza costs $12,000 and takes 72 hours to make.",
                        "Apples float in water because they are 25% air.",
                        "Saffron is the most expensive spice in the world, costing up to $5,000 per pound.",
                        "The average person eats about 35 tons of food in their lifetime.",
                        "Chocolate was once used as currency by the Aztecs.",
                        "Carrots were originally purple before orange varieties were developed in the Netherlands.",
                        "The sandwich is named after the Earl of Sandwich, who wanted to eat without leaving his gambling table."
                    },
                    Questions = new List<string>
                    {
                        "What's your favorite cuisine?",
                        "Do you enjoy cooking at home?",
                        "What's the most exotic food you've ever tried?",
                        "Is there a dish that reminds you of your childhood?",
                        "What food could you not live without?"
                    }
                },
                ["travel"] = new TopicData
                {
                    Introduction = "Travel opens our minds to new cultures and experiences! Where have you been or where would you like to go?",
                    Facts = new List<string>
                    {
                        "France is the most visited country in the world with over 89 million tourists annually.",
                        "There are more than 7,000 languages spoken around the world.",
                        "The Great Barrier Reef is the largest living structure on Earth, visible from space.",
                        "Monaco is smaller than Central Park in New York City.",
                        "The Trans-Siberian Railway is the longest railway in the world at 9,289 km.",
                        "Iceland has no mosquitoes.",
                        "The Dead Sea is the lowest point on Earth's surface at 430 meters below sea level.",
                        "Singapore is both a city and a country."
                    },
                    Questions = new List<string>
                    {
                        "What's your dream travel destination?",
                        "What's the most memorable trip you've taken?",
                        "Do you prefer beach vacations or mountain adventures?",
                        "Have you ever experienced culture shock while traveling?",
                        "What's on your travel bucket list?"
                    }
                },
                ["health"] = new TopicData
                {
                    Introduction = "Health is our greatest wealth! Taking care of our body and mind is essential. What aspects of health interest you?",
                    Facts = new List<string>
                    {
                        "The human heart beats about 100,000 times per day.",
                        "Laughing 100 times is equivalent to 15 minutes of exercise on a stationary bike.",
                        "Your nose can remember 50,000 different scents.",
                        "Walking for 30 minutes a day can reduce the risk of heart disease by 40%.",
                        "The human body contains enough iron to make a 3-inch nail.",
                        "Sleep deprivation can affect your health as much as being drunk.",
                        "Drinking water can boost your metabolism by up to 30%.",
                        "Stress can actually shrink your brain over time."
                    },
                    Questions = new List<string>
                    {
                        "What do you do to stay healthy?",
                        "Do you have a regular exercise routine?",
                        "How do you manage stress in your life?",
                        "What's your approach to maintaining a balanced diet?",
                        "Do you practice any form of meditation or mindfulness?"
                    }
                },
                ["books"] = new TopicData
                {
                    Introduction = "Books are windows to infinite worlds and ideas! What kind of books do you enjoy reading?",
                    Facts = new List<string>
                    {
                        "The Bible is the best-selling book of all time with over 5 billion copies sold.",
                        "The longest novel ever written is 'In Search of Lost Time' by Marcel Proust at 1.2 million words.",
                        "J.K. Rowling was rejected by 12 publishers before Harry Potter was accepted.",
                        "The first novel ever written is considered to be 'The Tale of Genji' from 11th century Japan.",
                        "Speed readers can read up to 1,000 words per minute.",
                        "There are over 130 million books in existence.",
                        "Dr. Seuss wrote 'Green Eggs and Ham' using only 50 different words.",
                        "The word 'bookworm' comes from actual insects that feed on book bindings."
                    },
                    Questions = new List<string>
                    {
                        "What's the best book you've read recently?",
                        "Do you prefer physical books or e-books?",
                        "Who is your favorite author?",
                        "What genre do you enjoy reading the most?",
                        "Is there a book that significantly impacted your life?"
                    }
                },
                ["general"] = new TopicData
                {
                    Introduction = "I'm happy to chat about anything! What's on your mind today?",
                    Facts = new List<string>
                    {
                        "The average person spends about 6 months of their lifetime waiting for red lights to turn green.",
                        "A group of flamingos is called a 'flamboyance'.",
                        "The inventor of the Pringles can is buried in one.",
                        "Bananas are berries, but strawberries aren't.",
                        "The shortest complete sentence in English is 'I am.'",
                        "A jiffy is an actual unit of time - 1/100th of a second.",
                        "The unicorn is the national animal of Scotland.",
                        "Humans are the only animals that blush."
                    },
                    Questions = new List<string>
                    {
                        "What topic would you like to explore today?",
                        "Is there something specific you'd like to learn about?",
                        "What's been on your mind lately?",
                        "Would you like to discuss technology, science, history, or something else?"
                    }
                }
            };
        }
    }

    public class TopicData
    {
        public string Introduction { get; set; } = string.Empty;
        public List<string> Facts { get; set; } = new();
        public List<string> Questions { get; set; } = new();
    }
}
