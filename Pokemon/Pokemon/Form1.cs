using PokeAPI;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pokemon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // Initializes controls created in the Designer file
            InitializeComponent();
        }

        // Event handler for the "Generate" button click
        // Triggers the async method that fetches Pokemon data
        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            await GenerateAndDisplayAsync();
        }

        // Main method that fetches Pokemon species data from the PokeAPI
        private async Task GenerateAndDisplayAsync()
        {
            try
            {
                // Read and trim the user input (species name or ID)
                string input = txtSpecies.Text?.Trim();

                // If the input is empty, show a message and stop
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Enter a species name or id.", "Input required");
                    return;
                }

                PokemonSpecies p = null;

                // If the input is a number, treat it as an ID
                if (int.TryParse(input, out int id))
                    p = await DataFetcher.GetApiObject<PokemonSpecies>(id);
                else
                    // Otherwise treat it as a name
                    p = await DataFetcher.GetNamedApiObject<PokemonSpecies>(input);

                // If the API returns nothing, show an error
                if (p == null)
                {
                    MessageBox.Show("Species not found.", "Error");
                    return;
                }

                // Display the Pokemon data
                DisplaySpecies(p);
            }
            catch (Exception ex)
            {
                // Catch any unexpected errors and show them
                MessageBox.Show("Error fetching species: " + ex.Message, "Error");
            }
        }

        // Takes a PokemonSpecies object and prints its data to the form
        private void DisplaySpecies(PokemonSpecies p)
        {
            // numeric and text fields
            lblNameValue.Text = p?.Name ?? "(unknown)";
            lblBaseHappinessValue.Text = p?.BaseHappiness.ToString() ?? "(unknown)";
            lblCaptureRateValue.Text = p?.CaptureRate.ToString() ?? "(unknown)";
            lblHabitatValue.Text = p?.Habitat?.Name ?? "(unknown)";
            lblGrowthRateValue.Text = p?.GrowthRate?.Name ?? "(unknown)";

            // Get the first available flavor text
            string flavor = p.FlavorTexts?
                .FirstOrDefault()
                .FlavorText ?? "(none)";

            // Display flavor text
            lblFlavorTextValue.Text = flavor;

            // Extract the first egg group
            string eggGroup = "(none)";
            try
            {
                var first = p.EggGroups?.FirstOrDefault();
                eggGroup = first?.Name ?? "(none)";
            }
            catch
            {
            }

            // Display egg group
            lblEggGroupValue.Text = eggGroup;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
