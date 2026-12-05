using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using OpenCardGame.Core;

namespace OpenCardGame.CardMaker.Services;

public class CardStorageService
{
    private readonly string _dataFolder;
    private readonly string _filePath;

    public CardStorageService()
    {
        // Zapisujemy w folderze aplikacji: /Data/cards.json
        _dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        _filePath = Path.Combine(_dataFolder, "cards.json");
    }

    public void Save(IEnumerable<Card> cards)
    {
        try
        {
            if (!Directory.Exists(_dataFolder))
                Directory.CreateDirectory(_dataFolder);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(cards, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd zapisu: {ex.Message}");
        }
    }

    public List<Card> Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                var cards = JsonSerializer.Deserialize<List<Card>>(json);
                if (cards != null) return cards;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd odczytu: {ex.Message}");
        }
        return new List<Card>();
    }
}