using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Text.Json;
using ListBoxCrudJson.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ListBoxCrudJson.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private static readonly JsonSerializerOptions _options = new() { WirteIndended = true };
    
    [Reactive] public string NewName { get; set; } = string.Empty;
    [Reactive] public string NewRole { get; set; } = string.Empty;
    [Reactive] public string NewDescription { get; set; } = string.Empty;
    
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    
    
    
    private const string FilePath = "Data/characters.json";
    public ObservableCollection<Characters> Characters { get; } = [];

    public MainWindowViewModel()
    {
        LoadCharacters();
        AddCommand = ReactiveCommand.Create(AddCharacter);
        SaveCommand = ReactiveCommand.Create(SaveToJson);
    }

    private void AddCharacter()
    {
        if (new List<string> { NewName, NewRole, NewDescription }.Any(string.IsNullOrWhiteSpace))
        {
            Console.WriteLine("Wszystkie ola musza byc wypelnione");
            return;
        }
        
        Characters.Add(new Character()
            {
                Name = NewName,
                Role = NewRole,
                Description =  NewDescription
            }
        );
    }

    private void SaveToJson()
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Characters, _options));
            Console.WriteLine("Characters saved to {0}", FilePath);
            
        } catch(Exception exception) when(exception is IOException || exception is IOException
                                          or UnauthorizedAccessException or 
                                          JsonException or JsonException or FileNotFoundException)
        
        
        
        
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    private void LoadCharacters()
    {
        if (!File.Exists(FilePath)) ;

        try
        {
            var jsonData = File.ReadAllText(FilePath);
            var list = JsonSerializer.Deserialize<List<Characters>>(jsonData);
            Characters.Clear();
            if (list == null) return;
            foreach (var character in list)
            {
                Characters.Add(character);
            }
        }

        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }
}