using System.Text.Json;

// deserialize mario json from file into List<Mario>
List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"))!;
// deserialize mario json from file into List<Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"))!;
// combine all characters into 1 list
List<Character> characters = [];
characters.AddRange(dks);
characters.AddRange(marios);

// display all characters
// foreach(Character character in characters)
// {
//   Console.WriteLine(character.Display());
// }
Console.Clear();

// display first character
// Console.WriteLine(characters.First().Display());

// display the first 5 characters
// foreach(Character character in characters.Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display every character except the first 5
// foreach(Character character in characters.Skip(5))
// {
//   Console.WriteLine(character.Display());
// }

// display characters 6-10
// foreach(Character character in characters.Skip(5).Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display last character
// Console.WriteLine(characters.Last().Display());

// first year character created
// Console.WriteLine(characters.Min(c => c.YearCreated));

// oldest character
// Console.WriteLine(characters.First(c => c.YearCreated == characters.Min(c => c.YearCreated)).Display());

// are there any characters created in 1995?
// bool Character1995 = characters.Any(c => c.YearCreated == 1995);
// Console.WriteLine($"Are there characters created in 1995: {Character1995}");
// how many characters were created in 1995
// Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1995)}");
// which characters were created in 1995
// foreach(CharacterDTO characterDTO in characters.Where(c => c.YearCreated == 1995).Select(c => new CharacterDTO{ Id = c.Id, Name = c.Name, Series = c.Series }).OrderBy(c => c.Name))
// {
//   Console.WriteLine(characterDTO.Display());
// }

// how many characters in total (all series)?
// int CharacterCount = characters.Count();
// Console.WriteLine($"There are {CharacterCount} characters in all series");
// how many characters appear in the Mario series?
// int MarioCount = characters.Where(c => c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {MarioCount} characters in the Mario series");
// how many characters appear in the Donkey Kong series?
// int DkCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count();
// Console.WriteLine($"There are {DkCount} characters in the Donkey Kong series");
// how many characters appear in the Mario & Donkey Kong series?
// int DkMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkMarioCount} characters that appear in Mario and Donkey Kong series");
// which characters (name only) appear in Mario and Donkey Kong?
// foreach(String? name in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// how many characters appear in Donkey Kong and not in Mario?
// int DkNotMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Series.Contains("Mario")).Count();
// Console.WriteLine($"There are {DkNotMarioCount} characters that appear in Donkey Kong and Not in Mario series");

// which character(s) has/have the most alias's?
// foreach(var obj in characters.Where(c => c.Alias.Count() == characters.Max(c => c.Alias.Count())).Select(c => new {c.Name, c.Alias})){
//   Console.WriteLine($"{obj.Name} has {obj.Alias.Count()} alias(s):\n\t{String.Join(", ", obj.Alias)}");
// }

// how many letters make up the longest character name(s)
// int LengthOfName = characters.Max(c => c.Name!.Length);
// Console.WriteLine($"There are {characters.Max(c => c.Name!.Length)} letters in the longest character's name");
// which characters have the longest name?
// foreach(string? name in characters.Where(c => c.Name!.Length == LengthOfName).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }

// all characters grouped by year created
// var CharactersByYearCreated = characters.GroupBy(c => c.YearCreated);
// foreach(var characterByYearCreated in CharactersByYearCreated)
// {
//   Console.WriteLine(characterByYearCreated.Key);
//   foreach(var character in characterByYearCreated) {
//     Console.WriteLine($"\t{character.Name}");
//   }
// }
// Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1981)}");
// which characters were created in 1995 (name & description only)
// foreach(var obj in characters.Where(c => c.YearCreated == 1981).Select(c => new { c.Name, c.Description }))
//  {
//   Console.WriteLine($"{obj.Name} - {obj.Description}");
// }
// int MarioCount = characters.Where(c => c.Series.Contains("Mario")).Count(c=> c.YearCreated == 1981);
// Console.WriteLine($"There are {MarioCount} characters in the Mario series that were created in 1981");
// foreach(String? name in characters.Where(c=> c.Series.Contains("Mario") && c.YearCreated == 1981).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// int DkCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count(c=> c.YearCreated == 1981);
// Console.WriteLine($"There are {DkCount} characters in the Donkey Kong series that were created in 1981"); 
// foreach(String? name in characters.Where(c=> c.Series.Contains("Donkey Kong") && c.YearCreated == 1981).Select(c => c.Name))
//   Console.WriteLine($"\t{name}");
// int DkFirstAppearanceCount = characters.Where(c => c.FirstAppearance == "Donkey Kong 64").Count();
// Console.WriteLine($"There are {DkFirstAppearanceCount} characters that first appeared in Donkey Kong 64");
// foreach(String? name in characters.Where(c => c.FirstAppearance == "Donkey Kong 64").Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// bool NoAlias = characters.Any(c => c.Alias.Count() == 0);
// Console.WriteLine($"Are there any characters with no alias's? {NoAlias}");
// ----------------------------------------
// int charactersWithNoAliasCount = characters.Count(c => c.Alias.Count() == 0);
// Console.WriteLine($"There are {charactersWithNoAliasCount} characters with no alias's"); 
// foreach(var obj in characters.Where(c => c.Alias.Count() == 0).Select(c => new { c.Name, c.Alias, c.Series }))
// {
//   Console.WriteLine($"Name: {obj.Name}");
//   Console.WriteLine($"Alias: {(obj.Alias.Count() > 0 ? String.Join(", ", obj.Alias) : "None")}");
//   Console.WriteLine($"Series: {String.Join(", ", obj.Series)}\n");
// }
// -----------------------------------------
// int marioNoAliasCount = characters.Where(c => c.Series.Contains("Mario")).Count(c => c.Alias.Count() == 0);
// Console.WriteLine($"There are {marioNoAliasCount} characters in the Mario series with no alias's");
// bool MarioNoAlias = characters.Where(c => c.Series.Contains("Mario")).Any(c => c.Alias.Count() == 0);
// Console.WriteLine($"Are there any characters in the Mario series with no alias's? {MarioNoAlias}");
// int MarioNoAliasCount = characters.Where(c => c.Series.Contains("Mario")).Count(c => c.Alias.Count() == 0);
// Console.WriteLine($"There are {MarioNoAliasCount} characters in the Mario series with no alias's");
// foreach(String? name in characters.Where(c => c.Series.Contains("Mario") && c.Alias.Count() == 0).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// 
// int dkNoAliasCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count(c => c.Alias.Count() == 0);
// Console.WriteLine($"There are {dkNoAliasCount} characters in the Donkey Kong series with no alias's");
// foreach(String? name in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Alias.Count() == 0).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// int DkWithNoAliasCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count(c => c.Alias.Count() == 0);
// Console.WriteLine($"There are {DkWithNoAliasCount} characters in the Donkey Kong series with no alias's"); 
// foreach(var obj in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Alias.Count() == 0).Select(c => new { c.Name, c.Alias }))
// {
//   Console.WriteLine($"Name: {obj.Name}");
//   Console.WriteLine($"Alias: {(obj.Alias.Count() > 0 ? String.Join(", ", obj.Alias) : "None")}\n");
// }
// bool SnowmadKing = characters.Any(c => c.Alias.Contains("Snowmad King"));
// Console.WriteLine($"Is Snowmad King a character? {SnowmadKing}");
// int Snowmad = characters.Where(c => c.Alias.Contains("Snowmad King")).Count();
// Console.WriteLine($"There are {Snowmad} characters with the alias Snowmad King");
// {
//   Console.WriteLine($"Name: {characters.Where(c => c.Alias.Contains("Snowmad King")).Select(c => c.Name).First()}");
// }
// bool winterKong = characters.Where(c => c.Alias.Contains("Winter Kong")).Any();
// Console.WriteLine($"Is Winter Kong a character? {winterKong}");
// int winterKongCount = characters.Where(c => c.Alias.Contains("Winter Kong")).Count();
// Console.WriteLine($"There are {winterKongCount} characters with the alias Winter Kong");

// foreach(var obj in characters.Where(c => c.Alias.Contains("Winter Kong")).Select(c => new { c.Name, c.Alias }))
// {
//   Console.WriteLine($"Name: {obj.Name}");
//   Console.WriteLine($"Alias: {String.Join(", ", obj.Alias)}\n");
// }
// int kremlingCount = characters.Where(c => c.Species == "Kremling").Count();
// Console.WriteLine($"There are {kremlingCount} Kremling characters");
// foreach(String? name in characters.Where(c => c.Species == "Kremling").Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// int marioHumanCount = characters.Where(c => c.Series.Contains("Mario")).Count(c => c.Species == "Human");
// // Console.WriteLine($"There are {marioHumanCount} Human characters in the Mario series");
// foreach(String? name in characters.Where(c => c.Series.Contains("Mario") && c.Species == "Human").Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// int marioKoopaCount = characters.Where(c => c.Series.Contains("Mario")).Count(c => c.Species == "Koopa");
// Console.WriteLine($"There are {marioKoopaCount} Koopa characters in the Mario series");
// foreach(String? name in characters.Where(c => c.Series.Contains("Mario") && c.Species == "Koopa").Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }
// int marioOtherCount = characters.Where(c => c.Series.Contains("Mario"))
//     .Count(c => c.Species != "Human" && c.Species != "Koopa");

// Console.WriteLine($"There are {marioOtherCount} non-Human/Koopa characters in the Mario series");
// foreach(var obj in characters
//     .Where(c => c.Series.Contains("Mario") && c.Species != "Human" && c.Species != "Koopa")
//     .Select(c => new { c.Name, c.Species }))
// {
//   Console.WriteLine($"Name: {obj.Name} - Species: {obj.Species}");
// }
foreach(var obj in characters
    .Where(c => c.Series.Contains("Donkey Kong") && c.Species != "Human" && c.Species != "Kong")
    .Select(c => new { c.Name, c.Species }))
{
  Console.WriteLine($"Name: {obj.Name} - Species: {obj.Species}");
}