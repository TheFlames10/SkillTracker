using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.IO;
using System.Text.Json;
using SkillTracker;

namespace SkillTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a list of skills
            List<Skill> skillList = LoadSkills();

            bool keepRunning = true;

            while (keepRunning)
            {
                Console.WriteLine("\n=== SkillTracker Menu ===");
                Console.WriteLine("1. Add a new skill");
                Console.WriteLine("2. View all skills");
                Console.WriteLine("3. Update a skill");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        // Logic to add a new skill
                        Console.Write("Enter skill name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter skill category: ");
                        string category = Console.ReadLine();

                        Console.Write("Enter confidence level (1-10): ");
                        string confidenceInput = Console.ReadLine();
                        int confidenceLevel;

                        // Validate input
                        while (!int.TryParse(confidenceInput, out confidenceLevel) || confidenceLevel < 1 || confidenceLevel > 10)
                        {
                            Console.Write("Invalid input. Please enter a confidence level between 1 and 10: ");
                            confidenceInput = Console.ReadLine();
                        }

                        Skill newSkill = new Skill(name, category, confidenceLevel);
                        skillList.Add(newSkill);
                        SaveSkills(skillList);

                        Console.WriteLine($"Skill '{name}' added successfully!");
                        break;
                    case "2":
                        // Logic to view skills
                        if (skillList.Count == 0)
                        {
                            Console.WriteLine("No skills available.");
                        }
                        else
                        {
                            Console.WriteLine("\n=== List of Skills ===");
                            Console.WriteLine($"{"#",3} {"Name",-20} {"Category",-15} {"Confidence",10}");

                            Console.WriteLine(new string('-', 50));

                            int index = 1;
                            foreach (Skill skill in skillList)
                            {
                                Console.WriteLine($"{index,3} {skill.Name,-20} {skill.Category,-15} {skill.ConfidenceLevel,0}/10");
                                index++;
                            }
                        }
                        break;
                    case "3":
                        // Logic to update a skill
                        if (skillList.Count == 0)
                        {
                            Console.WriteLine("No skills available to update.");
                            break;
                        }

                        Console.Write("Enter the name of the skill you want to update: ");
                        string searchName = Console.ReadLine();

                        // Search for the skill (case-insensitive)
                        Skill skillToUpdate = skillList.Find(skill => skill.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase));

                        if (skillToUpdate == null)
                        {
                            Console.WriteLine($"Skill \"{searchName}\" not found.");
                        }
                        else
                        {
                            Console.WriteLine($"Found skill: {skillToUpdate.Name} (Confidence: {skillToUpdate.ConfidenceLevel}/10, Category: {skillToUpdate.Category})");
                            Console.WriteLine("What would you like to update?");
                            Console.WriteLine("1. Confidence Level");
                            Console.WriteLine("2. Category");
                            Console.Write("Enter your choice: ");
                            string updateChoice = Console.ReadLine();

                            if (updateChoice == "1")
                            {
                                Console.Write("Enter new confidence level (1-10): ");
                                string updatedConfidenceInput = Console.ReadLine();
                                int newLevel;

                                while (!int.TryParse(updatedConfidenceInput, out newLevel) || newLevel < 1 || newLevel > 10)
                                {
                                    Console.Write("Invalid input. Enter a number from 1 to 10: ");
                                    updatedConfidenceInput = Console.ReadLine();
                                }

                                skillToUpdate.ConfidenceLevel = newLevel;
                                SaveSkills(skillList);
                                Console.WriteLine("Confidence level updated successfully.");
                            }
                            else if (updateChoice == "2")
                            {
                                Console.Write("Enter new category: ");
                                string newCategory = Console.ReadLine();
                                skillToUpdate.Category = newCategory;
                                SaveSkills(skillList);
                                Console.WriteLine("Category updated successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid update choice.");
                            }
                        }
                        break;
                    case "4":
                        Console.WriteLine("Goodbye!");
                        keepRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void SaveSkills(List<Skill> skills)
        {
            string jsonString = JsonSerializer.Serialize(skills, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("skills.json", jsonString);
        }

        static List<Skill> LoadSkills()
        {
            if (!File.Exists("skills.json"))
            {
                return new List<Skill>();
            }

            string jsonString = File.ReadAllText("skills.json");

            try
            {
                List<Skill>? loadedSkills = JsonSerializer.Deserialize<List<Skill>>(jsonString);
                return loadedSkills ?? new List<Skill>();
            }
            catch
            {
                Console.WriteLine("Error reading skills file. Starting with an empty list.");
                return new List<Skill>();
            }
        }
    }
}