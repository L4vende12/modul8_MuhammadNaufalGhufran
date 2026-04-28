using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class BankTransferConfig
{
    public string lang { get; set; }
    public TransferDetails transfer { get; set; }
    public List<string> methods { get; set; }
    public ConfirmationDetails confirmation { get; set; }

    public class TransferDetails
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
    }

    public class ConfirmationDetails
    {
        public string en { get; set; }
        public string id { get; set; }
    }

    public BankTransferConfig()
    {
        lang = "en";
        transfer = new TransferDetails
        {
            threshold = 25000000,
            low_fee = 6500,
            high_fee = 15000
        };
        methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
        confirmation = new ConfirmationDetails
        {
            en = "yes",
            id = "ya"
        };
    }
}

public class ConfigLoader
{
    private const string filePath = "bank_transfer_config.json";
    public BankTransferConfig config;

    public ConfigLoader()
    {
        try
        {
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                config = JsonSerializer.Deserialize<BankTransferConfig>(jsonString);
            }
            else
            {
                config = new BankTransferConfig();
                SaveConfig();
            }
        }
        catch (Exception)
        {
            config = new BankTransferConfig();
        }
    }

    private void SaveConfig()
    {
        string jsonString = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, jsonString);
    }
}