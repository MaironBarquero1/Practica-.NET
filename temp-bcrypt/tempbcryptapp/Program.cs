using System;
using BCrypt.Net;
var users = new []
{
    ("Alicia", "A0H_samplehash_1"),
    ("Roberto", "A0H_samplehash_2"),
    ("Carlos", "A0H_samplehash_3"),
    ("Diana", "A0H_samplehash_4"),
    ("Elena", "A0H_samplehash_5")
};
foreach (var (name, pass) in users)
{
    Console.WriteLine($"{name}|{BCrypt.Net.BCrypt.HashPassword(pass)}");
}
