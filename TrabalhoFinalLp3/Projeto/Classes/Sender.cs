using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TrabalhoFinalLp3.Application.Contracts;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.UseCases;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3
{
    class Sender : Var
    {
        private readonly IPokemonRepository pokemonRepository;
        private readonly GetAvailableMovesUseCase getAvailableMoves;
        private readonly GetMoveDescriptionUseCase getMoveDescription;
        private readonly PrepareBattleUseCase prepareBattle;

        public Sender(BattleSession session, IPokemonRepository pokemonRepository,
            ITypeChartRepository typeChartRepository, IRandomNumberGenerator random)
            : base(session, typeChartRepository)
        {
            this.pokemonRepository = pokemonRepository ?? throw new ArgumentNullException(nameof(pokemonRepository));
            getAvailableMoves = new GetAvailableMovesUseCase(pokemonRepository);
            getMoveDescription = new GetMoveDescriptionUseCase(pokemonRepository);
            prepareBattle = new PrepareBattleUseCase(pokemonRepository, random);
        }

        public void Enviar(Form1 forms)
        {
            ComboBox[] player1Moves = { forms.Skill1P1, forms.Skill2P1, forms.Skill3P1, forms.Skill4P1 };
            ComboBox[] player2Moves = { forms.Skill1P2, forms.Skill2P2, forms.Skill3P2, forms.Skill4P2 };
            if (!AreDistinct(player1Moves) || !AreDistinct(player2Moves))
            {
                MessageBox.Show("Tem skills iguais em 1 ou nos 2 pokemons, arruma isso ae");
                return;
            }
            if (player1Moves.Concat(player2Moves).Any(move => string.IsNullOrWhiteSpace(move.Text)))
            {
                MessageBox.Show("Tem skills em branco ae");
                return;
            }

            prepareBattle.Execute(Session,
                forms.PokeBoxP1.Text, Convert.ToInt32(forms.numLVLP1.Value), player1Moves.Select(move => move.Text),
                forms.PokeBoxP2.Text, Convert.ToInt32(forms.numLVLP2.Value), player2Moves.Select(move => move.Text));

            var random = new Random();
            forms.battlemusic.URL = Directory.GetCurrentDirectory() + $@"\battle{random.Next(1, 3)}.MP3";
            forms.battlemusic.Ctlcontrols.play();
            forms.battlemusic.settings.setMode("loop", true);

            DisplayPlayer(Session.Player1, forms, 1);
            DisplayPlayer(Session.Player2, forms, 2);
            forms.atkbonusP1.Text = "1";
            forms.defbonusP1.Text = "1";
            forms.atkbonusP2.Text = "1";
            forms.defbonusP2.Text = "1";
            forms.Atk1P1.Enabled = forms.Atk2P1.Enabled = forms.Atk3P1.Enabled = forms.Atk4P1.Enabled = true;
            forms.Atk1P2.Enabled = forms.Atk2P2.Enabled = forms.Atk3P2.Enabled = forms.Atk4P2.Enabled = true;
            ClearStatusImages(forms);
            forms.tabPokControl.SelectedTab = forms.tabPok1;
            TryLoadImage(forms.BattleImgP1, Session.Player1.Pokemon.ImagePath);
            TryLoadImage(forms.BattleImgP2, Session.Player2.Pokemon.ImagePath);
        }

        private static bool AreDistinct(ComboBox[] skills)
        {
            return skills.Select(skill => skill.Text).Distinct(StringComparer.OrdinalIgnoreCase).Count() == skills.Length;
        }

        private void DisplayPlayer(PlayerBattleState player, Form1 forms, int playerNumber)
        {
            bool first = playerNumber == 1;
            if (first)
            {
                forms.Tipo1PokP1.Text = player.Pokemon.PrimaryType;
                forms.Tipo2PokP1.Text = player.Pokemon.SecondaryType ?? string.Empty;
                forms.AtkFsP1.Text = player.PhysicalAttack.ToString(); forms.AtkSpP1.Text = player.SpecialAttack.ToString();
                forms.DefFsP1.Text = player.PhysicalDefense.ToString(); forms.DefSpP1.Text = player.SpecialDefense.ToString();
                forms.VelPokP1.Text = player.Speed.ToString(); forms.NomePokeP1.Text = player.Pokemon.Name;
            }
            else
            {
                forms.Tipo1PokP2.Text = player.Pokemon.PrimaryType;
                forms.Tipo2PokP2.Text = player.Pokemon.SecondaryType ?? string.Empty;
                forms.AtkFsP2.Text = player.PhysicalAttack.ToString(); forms.AtkSpP2.Text = player.SpecialAttack.ToString();
                forms.DefFsP2.Text = player.PhysicalDefense.ToString(); forms.DefSpP2.Text = player.SpecialDefense.ToString();
                forms.VelPokP2.Text = player.Speed.ToString(); forms.NomePokeP2.Text = player.Pokemon.Name;
            }
            if (first) AttBarrasP1(100, 100, forms); else AttBarrasP2(100, 100, forms);

            PictureBox pokedex = first ? forms.PokedexP1img : forms.PokedexP2img;
            TryLoadImage(pokedex, player.Pokemon.ImagePath);
            PopulateMoves(player, forms, playerNumber);
            TryLoadImage(first ? forms.ImgPok1 : forms.ImgPok2, player.Pokemon.ImagePath);
            TryLoadImage(first ? forms.ImgPokInim2 : forms.ImgPokInim1, player.Pokemon.ImagePath);
        }

        private void PopulateMoves(PlayerBattleState player, Form1 forms, int playerNumber)
        {
            bool first = playerNumber == 1;
            Label[] types = first
                ? new[] { forms.TipoS1P1, forms.TipoS2P1, forms.TipoS3P1, forms.TipoS4P1 }
                : new[] { forms.TipoS1P2, forms.TipoS2P2, forms.TipoS3P2, forms.TipoS4P2 };
            Label[] powers = first
                ? new[] { forms.PoderS1P1, forms.PoderS2P1, forms.PoderS3P1, forms.PoderS4P1 }
                : new[] { forms.PoderS1P2, forms.PoderS2P2, forms.PoderS3P2, forms.PoderS4P2 };
            Label[] accuracies = first
                ? new[] { forms.AcertoS1P1, forms.AcertoS2P1, forms.AcertoS3P1, forms.AcertoS4P1 }
                : new[] { forms.AcertoS1P2, forms.AcertoS2P2, forms.AcertoS3P2, forms.AcertoS4P2 };
            Label[] priorities = first
                ? new[] { forms.PrioridadeS1P1, forms.PrioridadeS2P1, forms.PrioridadeS3P1, forms.PrioridadeS4P1 }
                : new[] { forms.PrioridadeS1P2, forms.PrioridadeS2P2, forms.PrioridadeS3P2, forms.PrioridadeS4P2 };
            Label[] maximumUses = first
                ? new[] { forms.QuantMaxS1P1, forms.QuantMaxS2P1, forms.QuantMaxS3P1, forms.QuantMaxS4P1 }
                : new[] { forms.QuantMaxS1P2, forms.QuantMaxS2P2, forms.QuantMaxS3P2, forms.QuantMaxS4P2 };
            Label[] remainingUses = first
                ? new[] { forms.QuantAtualS1P1, forms.QuantAtualS2P1, forms.QuantAtualS3P1, forms.QuantAtualS4P1 }
                : new[] { forms.QuantAtualS1P2, forms.QuantAtualS2P2, forms.QuantAtualS3P2, forms.QuantAtualS4P2 };
            Label[] titles = first
                ? new[] { forms.txtHab1P1, forms.txtHab2P1, forms.txtHab3P1, forms.txtHab4P1 }
                : new[] { forms.txtHab1P2, forms.txtHab2P2, forms.txtHab3P2, forms.txtHab4P2 };
            PictureBox[] categories = first
                ? new[] { forms.skilcatS1P1, forms.skilcatS2P1, forms.skilcatS3P1, forms.skilcatS4P1 }
                : new[] { forms.skilcatS1P2, forms.skilcatS2P2, forms.skilcatS3P2, forms.skilcatS4P2 };
            Button[] buttons = first
                ? new[] { forms.Atk1P1, forms.Atk2P1, forms.Atk3P1, forms.Atk4P1 }
                : new[] { forms.Atk1P2, forms.Atk2P2, forms.Atk3P2, forms.Atk4P2 };

            for (int i = 0; i < player.Moves.Count; i++)
            {
                Move move = player.Moves[i];
                types[i].Text = move.Type;
                powers[i].Text = move.Power.ToString();
                accuracies[i].Text = move.Accuracy.ToString();
                priorities[i].Text = move.Priority.ToString();
                maximumUses[i].Text = move.MaximumUses.ToString();
                remainingUses[i].Text = move.RemainingUses.ToString();
                titles[i].Text = "HABILIDADE " + (i + 1) + " - " + move.Name;
                buttons[i].Text = move.Name;
                CategoriaSkill(move.Category, categories[i]);
            }
        }

        private static void TryLoadImage(PictureBox target, string relativePath)
        {
            try { target.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + relativePath); }
            catch { target.Image = null; }
        }

        private static void ClearStatusImages(Form1 forms)
        {
            forms.tab1P1stIMG.Image = forms.tab2P1stIMG.Image = forms.battleP1st.Image = null;
            forms.tab1P2stIMG.Image = forms.tab2P2stIMG.Image = forms.battleP2st.Image = null;
        }

        public void MudandoPok(ComboBox player, ComboBox s1, ComboBox s2, ComboBox s3, ComboBox s4, PictureBox image)
        {
            s1.Items.Clear(); s2.Items.Clear(); s3.Items.Clear(); s4.Items.Clear();
            Pokemon pokemon = pokemonRepository.FindByName(player.Text);
            if (pokemon == null) return;
            TryLoadImage(image, pokemon.ImagePath);
            var skills = getAvailableMoves.Execute(player.Text);
            if (skills.Count == 0)
                MessageBox.Show("esse pokemon não possui skills válidas, escolha outro");
            else
                foreach (Move skill in skills)
                {
                    s1.Items.Add(skill.Name); s2.Items.Add(skill.Name);
                    s3.Items.Add(skill.Name); s4.Items.Add(skill.Name);
                }
        }

        public void MudandoSkill(ComboBox skill, Label description)
        {
            description.Text = "Descrição: " + getMoveDescription.Execute(skill.Text);
        }
    }
}
