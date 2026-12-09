using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Data;
using System.IO;
using System.Windows.Forms;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3
{
    class Var
    {
        protected readonly BattleSession Session;

        public Var(BattleSession session)
        {
            Session = session;
        }

        private Move MoveAt(PlayerBattleState player, int slot)
        {
            return player.Moves[slot - 1];
        }

        protected int S1P1CAT { get { return MoveAt(Session.Player1, 1).Category; } set { MoveAt(Session.Player1, 1).Category = value; } }
        protected int S2P1CAT { get { return MoveAt(Session.Player1, 2).Category; } set { MoveAt(Session.Player1, 2).Category = value; } }
        protected int S3P1CAT { get { return MoveAt(Session.Player1, 3).Category; } set { MoveAt(Session.Player1, 3).Category = value; } }
        protected int S4P1CAT { get { return MoveAt(Session.Player1, 4).Category; } set { MoveAt(Session.Player1, 4).Category = value; } }
        protected int S1P2CAT { get { return MoveAt(Session.Player2, 1).Category; } set { MoveAt(Session.Player2, 1).Category = value; } }
        protected int S2P2CAT { get { return MoveAt(Session.Player2, 2).Category; } set { MoveAt(Session.Player2, 2).Category = value; } }
        protected int S3P2CAT { get { return MoveAt(Session.Player2, 3).Category; } set { MoveAt(Session.Player2, 3).Category = value; } }
        protected int S4P2CAT { get { return MoveAt(Session.Player2, 4).Category; } set { MoveAt(Session.Player2, 4).Category = value; } }

        protected string P1FOTO { get { return Session.Player1.Pokemon.ImagePath; } set { Session.Player1.Pokemon.ImagePath = value; } }
        protected string P2FOTO { get { return Session.Player2.Pokemon.ImagePath; } set { Session.Player2.Pokemon.ImagePath = value; } }
        protected string P1SOUND { get { return Session.Player1.Pokemon.CryPath; } set { Session.Player1.Pokemon.CryPath = value; } }
        protected string P2SOUND { get { return Session.Player2.Pokemon.CryPath; } set { Session.Player2.Pokemon.CryPath = value; } }

        protected string S1P1FOTO { get { return MoveAt(Session.Player1, 1).ImagePath; } set { MoveAt(Session.Player1, 1).ImagePath = value; } }
        protected string S2P1FOTO { get { return MoveAt(Session.Player1, 2).ImagePath; } set { MoveAt(Session.Player1, 2).ImagePath = value; } }
        protected string S3P1FOTO { get { return MoveAt(Session.Player1, 3).ImagePath; } set { MoveAt(Session.Player1, 3).ImagePath = value; } }
        protected string S4P1FOTO { get { return MoveAt(Session.Player1, 4).ImagePath; } set { MoveAt(Session.Player1, 4).ImagePath = value; } }
        protected string S1P2FOTO { get { return MoveAt(Session.Player2, 1).ImagePath; } set { MoveAt(Session.Player2, 1).ImagePath = value; } }
        protected string S2P2FOTO { get { return MoveAt(Session.Player2, 2).ImagePath; } set { MoveAt(Session.Player2, 2).ImagePath = value; } }
        protected string S3P2FOTO { get { return MoveAt(Session.Player2, 3).ImagePath; } set { MoveAt(Session.Player2, 3).ImagePath = value; } }
        protected string S4P2FOTO { get { return MoveAt(Session.Player2, 4).ImagePath; } set { MoveAt(Session.Player2, 4).ImagePath = value; } }

        protected string S1P1NOME { get { return MoveAt(Session.Player1, 1).Name; } set { MoveAt(Session.Player1, 1).Name = value; } }
        protected string S2P1NOME { get { return MoveAt(Session.Player1, 2).Name; } set { MoveAt(Session.Player1, 2).Name = value; } }
        protected string S3P1NOME { get { return MoveAt(Session.Player1, 3).Name; } set { MoveAt(Session.Player1, 3).Name = value; } }
        protected string S4P1NOME { get { return MoveAt(Session.Player1, 4).Name; } set { MoveAt(Session.Player1, 4).Name = value; } }
        protected string S1P2NOME { get { return MoveAt(Session.Player2, 1).Name; } set { MoveAt(Session.Player2, 1).Name = value; } }
        protected string S2P2NOME { get { return MoveAt(Session.Player2, 2).Name; } set { MoveAt(Session.Player2, 2).Name = value; } }
        protected string S3P2NOME { get { return MoveAt(Session.Player2, 3).Name; } set { MoveAt(Session.Player2, 3).Name = value; } }
        protected string S4P2NOME { get { return MoveAt(Session.Player2, 4).Name; } set { MoveAt(Session.Player2, 4).Name = value; } }

        protected string S1P1Efeito { get { return MoveAt(Session.Player1, 1).Effect; } set { MoveAt(Session.Player1, 1).Effect = value; } }
        protected string S2P1Efeito { get { return MoveAt(Session.Player1, 2).Effect; } set { MoveAt(Session.Player1, 2).Effect = value; } }
        protected string S3P1Efeito { get { return MoveAt(Session.Player1, 3).Effect; } set { MoveAt(Session.Player1, 3).Effect = value; } }
        protected string S4P1Efeito { get { return MoveAt(Session.Player1, 4).Effect; } set { MoveAt(Session.Player1, 4).Effect = value; } }
        protected string S1P2Efeito { get { return MoveAt(Session.Player2, 1).Effect; } set { MoveAt(Session.Player2, 1).Effect = value; } }
        protected string S2P2Efeito { get { return MoveAt(Session.Player2, 2).Effect; } set { MoveAt(Session.Player2, 2).Effect = value; } }
        protected string S3P2Efeito { get { return MoveAt(Session.Player2, 3).Effect; } set { MoveAt(Session.Player2, 3).Effect = value; } }
        protected string S4P2Efeito { get { return MoveAt(Session.Player2, 4).Effect; } set { MoveAt(Session.Player2, 4).Effect = value; } }

        protected string S1P1Efetividade { get { return MoveAt(Session.Player1, 1).EffectMagnitude; } set { MoveAt(Session.Player1, 1).EffectMagnitude = value; } }
        protected string S2P1Efetividade { get { return MoveAt(Session.Player1, 2).EffectMagnitude; } set { MoveAt(Session.Player1, 2).EffectMagnitude = value; } }
        protected string S3P1Efetividade { get { return MoveAt(Session.Player1, 3).EffectMagnitude; } set { MoveAt(Session.Player1, 3).EffectMagnitude = value; } }
        protected string S4P1Efetividade { get { return MoveAt(Session.Player1, 4).EffectMagnitude; } set { MoveAt(Session.Player1, 4).EffectMagnitude = value; } }
        protected string S1P2Efetividade { get { return MoveAt(Session.Player2, 1).EffectMagnitude; } set { MoveAt(Session.Player2, 1).EffectMagnitude = value; } }
        protected string S2P2Efetividade { get { return MoveAt(Session.Player2, 2).EffectMagnitude; } set { MoveAt(Session.Player2, 2).EffectMagnitude = value; } }
        protected string S3P2Efetividade { get { return MoveAt(Session.Player2, 3).EffectMagnitude; } set { MoveAt(Session.Player2, 3).EffectMagnitude = value; } }
        protected string S4P2Efetividade { get { return MoveAt(Session.Player2, 4).EffectMagnitude; } set { MoveAt(Session.Player2, 4).EffectMagnitude = value; } }

        protected int P1IV { get { return Session.Player1.IndividualValue; } set { Session.Player1.IndividualValue = value; } }
        protected int P2IV { get { return Session.Player2.IndividualValue; } set { Session.Player2.IndividualValue = value; } }
        protected int acaop1 { get { return Session.Player1SelectedMove; } set { Session.Player1SelectedMove = value; } }
        protected int acaop2 { get { return Session.Player2SelectedMove; } set { Session.Player2SelectedMove = value; } }
        protected int turno { get { return Session.Turn; } set { Session.Turn = value; } }
        protected int p1slpturn { get { return Session.Player1.SleepTurnsRemaining; } set { Session.Player1.SleepTurnsRemaining = value; } }
        protected int p2slpturn { get { return Session.Player2.SleepTurnsRemaining; } set { Session.Player2.SleepTurnsRemaining = value; } }
        protected int atk1 { get { return Session.Player1.AttackStage; } set { Session.Player1.AttackStage = value; } }
        protected int atk2 { get { return Session.Player2.AttackStage; } set { Session.Player2.AttackStage = value; } }
        protected int def1 { get { return Session.Player1.DefenseStage; } set { Session.Player1.DefenseStage = value; } }
        protected int def2 { get { return Session.Player2.DefenseStage; } set { Session.Player2.DefenseStage = value; } }
        protected int Burnp1 { get { return Session.Player1.IsBurned ? 1 : 0; } set { Session.Player1.IsBurned = value == 1; } }
        protected int Burnp2 { get { return Session.Player2.IsBurned ? 1 : 0; } set { Session.Player2.IsBurned = value == 1; } }
        protected int ParalyseP1 { get { return Session.Player1.IsParalyzed ? 1 : 0; } set { Session.Player1.IsParalyzed = value == 1; } }
        protected int ParalyseP2 { get { return Session.Player2.IsParalyzed ? 1 : 0; } set { Session.Player2.IsParalyzed = value == 1; } }
        protected int SleepP1 { get { return Session.Player1.IsSleeping ? 1 : 0; } set { Session.Player1.IsSleeping = value == 1; } }
        protected int SleepP2 { get { return Session.Player2.IsSleeping ? 1 : 0; } set { Session.Player2.IsSleeping = value == 1; } }
        protected decimal P1HPMax { get { return Session.Player1.MaximumHp; } set { Session.Player1.MaximumHp = value; } }
        protected decimal P2HPMax { get { return Session.Player2.MaximumHp; } set { Session.Player2.MaximumHp = value; } }
        protected decimal P1HPAtual { get { return Session.Player1.CurrentHp; } set { Session.Player1.CurrentHp = value; } }
        protected decimal P2HPAtual { get { return Session.Player2.CurrentHp; } set { Session.Player2.CurrentHp = value; } }

        public void actiongetter1(int vox)
        {
            acaop1 = vox;
        }

        public void actiongetter2(int vex)
        {
            acaop2 = vex;
        }

        protected int Ordem(Form1 forms)
        {
            int prioridadeP1 = 0, prioridadeP2 = 0, VeloP1, VeloP2;
            VeloP1 = Convert.ToInt32(forms.VelPokP1.Text);
            VeloP2 = Convert.ToInt32(forms.VelPokP2.Text);
            Random rand = new Random();
            switch (acaop1)
            {
                case 1:
                    {
                        prioridadeP1 = Convert.ToInt32(forms.PrioridadeS1P1.Text);
                        break;
                    }
                case 2:
                    {
                        prioridadeP1 = Convert.ToInt32(forms.PrioridadeS2P1.Text);
                        break;
                    }
                case 3:
                    {
                        prioridadeP1 = Convert.ToInt32(forms.PrioridadeS3P1.Text);
                        break;
                    }
                case 4:
                    {
                        prioridadeP1 = Convert.ToInt32(forms.PrioridadeS4P1.Text);
                        break;
                    }
            }
            switch (acaop2)
            {
                case 1:
                    {
                        prioridadeP2 = Convert.ToInt32(forms.PrioridadeS1P2.Text);
                        break;
                    }
                case 2:
                    {
                        prioridadeP2 = Convert.ToInt32(forms.PrioridadeS2P2.Text);
                        break;
                    }
                case 3:
                    {
                        prioridadeP2 = Convert.ToInt32(forms.PrioridadeS3P2.Text);
                        break;
                    }
                case 4:
                    {
                        prioridadeP2 = Convert.ToInt32(forms.PrioridadeS4P2.Text);
                        break;
                    }
            }
            if (prioridadeP1 > prioridadeP2)
                return 1;
            else if (prioridadeP2 > prioridadeP1)
                return 2;
            else if (prioridadeP1 == prioridadeP2 && VeloP1 > VeloP2)
                return 1;
            else if (prioridadeP1 == prioridadeP2 && VeloP2 > VeloP1)
                return 2;
            int tieBreak = 1;
            if (prioridadeP1 == prioridadeP2 && VeloP1 == VeloP2)
                tieBreak = rand.Next(1, 3);

            return BattleRules.DetermineOrder(prioridadeP1, prioridadeP2, VeloP1, VeloP2, tieBreak);
        }

        protected void ChangeStatsP1(string efeito, string efetividade, Label acerto, Form1 forms)
        {
            Random random = new Random();
            if (efeito == "Ataque" && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text))) 
            {
                if (Convert.ToInt32(efetividade) > 0 && atk1 < 6 && atk1 > -6)
                {
                    if ((atk1 + Convert.ToInt32(efetividade)) <= 6)
                        atk1 += Convert.ToInt32(efetividade);
                    else
                        atk1 = 6;
                    forms.atkbonusP1.Text = BattleRules.CalculateStageModifier(atk1).ToString();
                    forms.battleTXT.Text = "O ataque de " + forms.NomePokeP1.Text + " aumentou";
                }
                else if (Convert.ToInt32(efetividade) < 0 && atk2 < 6 && atk2 > -6)
                {
                    if ((atk2 + Convert.ToInt32(efetividade)) >= -6)
                        atk2 += Convert.ToInt32(efetividade);
                    else
                        atk2 = -6;
                    forms.atkbonusP2.Text = BattleRules.CalculateStageModifier(atk2).ToString();
                    forms.battleTXT.Text = "O ataque de " + forms.NomePokeP2.Text + " diminuiu";
                }
                else
                    forms.battleTXT.Text = "Nada aconteceu";
            }

            else if (efeito == "Defesa" && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
            {
                if (Convert.ToInt32(efetividade) > 0 && def1 < 6 && def1 > -6)
                {
                    if ((def1 + Convert.ToInt32(efetividade)) <= 6)
                        def1 += Convert.ToInt32(efetividade);
                    else
                        def1 = 6;
                    forms.defbonusP1.Text = BattleRules.CalculateStageModifier(def1).ToString();
                    forms.battleTXT.Text = "A defesa de " + forms.NomePokeP1.Text + " aumentou";
                }
                else if (Convert.ToInt32(efetividade) < 0 && def2 < 6 && def2 > -6)
                {
                    if ((def2 + Convert.ToInt32(efetividade)) >= -6)
                        def2 += Convert.ToInt32(efetividade);
                    else
                        def2 = -6;
                    forms.defbonusP2.Text = BattleRules.CalculateStageModifier(def2).ToString();
                    forms.battleTXT.Text = "A defesa de " + forms.NomePokeP2.Text + " diminuiu";
                }
            }
            else if (efeito == "Cura" && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
            {
                if (P1HPAtual == P1HPMax)
                    forms.battleTXT.Text = "nada aconteceu";
                else if (P1HPAtual + Convert.ToInt32(P1HPMax * (Convert.ToDecimal(efetividade) / 100)) > P1HPMax)
                {
                    P1HPAtual = P1HPMax;
                    AttBarrasP1(100, 100, forms);
                    forms.battleTXT.Text = "A Vida de " + forms.NomePokeP1.Text + " foi restaurada";
                }
                else
                {
                    P1HPAtual += Convert.ToInt32(P1HPMax * (Convert.ToDecimal(efetividade) / 100));
                    AttBarrasP1(P1HPAtual, P1HPMax, forms);
                    forms.battleTXT.Text = "A Vida de " + forms.NomePokeP1.Text + " foi restaurada";
                }
            }

            else if (efeito == "Queima")
            {
                if (Burnp2 == 0 && ParalyseP2 == 0 && SleepP2 == 0 && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    Burnp2 = 1;
                    forms.tab1P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.tab2P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.battleP2st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.battleTXT.Text = forms.NomePokeP2.Text + " está queimando";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else if (efeito == "Dorme")
            {
                if (Burnp2 == 0 && ParalyseP2 == 0 && SleepP2 == 0 && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    SleepP2 = 1;
                    p2slpturn = random.Next(1, 4);
                    forms.tab1P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.tab2P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.battleP2st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.battleTXT.Text = forms.NomePokeP2.Text + " está dormindo";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else if (efeito == "Paralisa")
            {
                if (Burnp2 == 0 && ParalyseP2 == 0 && SleepP2 == 0 && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    ParalyseP2 = 1;
                    forms.tab1P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.tab2P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.battleP2st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.battleTXT.Text = forms.NomePokeP2.Text + " está paralisado";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else if (efeito == "CuraStatus")
            {
                if (Burnp1 == 1 || ParalyseP1 == 1 || SleepP1 == 1 && (random.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    Burnp1 = 0;
                    ParalyseP1 = 0;
                    SleepP1 = 0;
                    forms.tab1P1stIMG.Image = null;
                    forms.tab2P2stIMG.Image = null;
                    forms.battleP1st.Image = null;
                    forms.battleTXT.Text = forms.NomePokeP1.Text + " não possui mais efeitos negativos";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else
                forms.battleTXT.Text = "Mas falhou";
        }
        protected void ChangeStatsP2(string efeito, string efetividade, Label acerto, Form1 forms) 
        {
            Random rand = new Random();
            if (efeito == "Ataque" && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
            {
                if (Convert.ToInt32(efetividade) > 0 && atk2 < 6 && atk2 > -6)
                {
                    if ((atk2 + Convert.ToInt32(efetividade)) <= 6)
                        atk2 += Convert.ToInt32(efetividade);
                    else
                        atk2 = 6;
                    forms.atkbonusP2.Text = BattleRules.CalculateStageModifier(atk2).ToString();
                    forms.battleTXT.Text = "O ataque de " + forms.NomePokeP2.Text + " aumentou";
                }
                else if (Convert.ToInt32(efetividade) < 0 && atk1 < 6 && atk1 > -6)
                {
                    if ((atk1 + Convert.ToInt32(efetividade)) >= -6)
                        atk1 += Convert.ToInt32(efetividade);
                    else
                        atk1 = -6;
                    forms.atkbonusP1.Text = BattleRules.CalculateStageModifier(atk1).ToString();
                    forms.battleTXT.Text = "O ataque de " + forms.NomePokeP1.Text + " diminuiu";
                }
                else
                    forms.battleTXT.Text = "Nada aconteceu";
            }
            else if (efeito == "Defesa" && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
            {
                if (Convert.ToInt32(efetividade) > 0 && def2 < 6 && def2 > -6)
                {
                    if ((def2 + Convert.ToInt32(efetividade)) <= 6)
                        def2 += Convert.ToInt32(efetividade);
                    else
                        def2 = 6;
                    forms.defbonusP2.Text = BattleRules.CalculateStageModifier(def2).ToString();
                    forms.battleTXT.Text = "A defesa de " + forms.NomePokeP2.Text + " aumentou";
                }
                else if (Convert.ToInt32(efetividade) < 0 && def1 < 6 && def1 > -6)
                {
                    if ((def1 + Convert.ToInt32(efetividade)) >= -6)
                        def1 += Convert.ToInt32(efetividade);
                    else
                        def1 = -6;
                    forms.defbonusP1.Text = BattleRules.CalculateStageModifier(def1).ToString();
                    forms.battleTXT.Text = "A defesa de " + forms.NomePokeP1.Text + " diminuiu";
                }
            }
            else if (efeito == "Cura" && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
            {
                if (P2HPAtual == P2HPMax)
                {
                    forms.battleTXT.Text = "nada aconteceu";
                }
                else if (P2HPAtual + Convert.ToInt32(P2HPMax * (Convert.ToDecimal(efetividade) / 100)) > P2HPMax)
                {
                    P2HPAtual = P2HPMax;
                    AttBarrasP1(100, 100, forms);
                    forms.battleTXT.Text = "A Vida de " + forms.NomePokeP2.Text + " foi restaurada";
                }
                else
                {
                    P2HPAtual += Convert.ToInt32(P2HPMax * (Convert.ToDecimal(efetividade) / 100));
                    AttBarrasP1(P2HPAtual, P2HPMax, forms);
                    forms.battleTXT.Text = "A Vida de " + forms.NomePokeP2.Text + " foi restaurada";
                }
            }
            else if (efeito == "Queima")
            {
                if (Burnp1 == 0 && ParalyseP1 == 0 && SleepP1 == 0 && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    Burnp1 = 1;
                    forms.tab1P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.tab2P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.battleP1st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\burn.jpg");
                    forms.battleTXT.Text = forms.NomePokeP1.Text + " está queimando";
                }
            }
            else if (efeito == "Dorme")
            {
                if ((Burnp1 == 0 && ParalyseP1 == 0 && SleepP1 == 0) && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    SleepP1 = 1;
                    p1slpturn = rand.Next(1, 4);
                    forms.tab1P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.tab2P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.battleP1st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\asleep.jpg");
                    forms.battleTXT.Text = forms.NomePokeP1.Text + " está dormindo";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else if (efeito == "Paralisa")
            {
                if (Burnp1 == 0 && ParalyseP1 == 0 && SleepP1 == 0 && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    ParalyseP1 = 1;
                    forms.tab1P1stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.tab2P2stIMG.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.battleP1st.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\paralysis.jpg");
                    forms.battleTXT.Text = forms.NomePokeP1.Text + " está paralisado";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else if (efeito == "CuraStatus")
            {
                if (Burnp2 == 1 || ParalyseP2 == 1 && (rand.Next(1, 101) <= Convert.ToInt32(acerto.Text)))
                {
                    Burnp2 = 0;
                    ParalyseP2 = 0;
                    forms.tab1P2stIMG.Image = null;
                    forms.tab2P1stIMG.Image = null;
                    forms.battleP2st.Image = null;
                    forms.battleTXT.Text = forms.NomePokeP2.Text + " não possui mais efeitos negativos";
                }
                else
                    forms.battleTXT.Text = "Mas falhou";
            }
            else
                forms.battleTXT.Text = "Mas falhou";
        }

        protected void AttBarrasP2(decimal hpatual, decimal hpmax, Form1 forms)
        {
            int conta = Convert.ToInt32((hpmax - hpatual) * 100 / hpmax);
            if (hpatual <= 0)
            {
                forms.tab1Hp2.Value = 0;
                forms.tab2Hp1.Value = 0;
                forms.BattleHPP2.Value = 0;
            }
            else
            {
                forms.tab1Hp2.Value = 100 - conta;
                forms.tab2Hp1.Value = 100 - conta;
                forms.BattleHPP2.Value = 100 - conta;
            }
        }

        protected void AttBarrasP1(decimal hpatual, decimal hpmax, Form1 forms)
        {
            int conta = Convert.ToInt32((hpmax - hpatual) * 100 / hpmax);
            int testvida = forms.tab1Hp1.Value;
            if (hpatual <= 0)
            {
                forms.tab1Hp1.Value = 0;
                forms.tab2Hp2.Value = 0;
                forms.BattleHPP1.Value = 0;
            }
            else
            {
                forms.tab1Hp1.Value = 100 - conta;
                forms.tab2Hp2.Value = 100 - conta;
                forms.BattleHPP1.Value = 100 - conta;
            }
        }

        protected bool TestarSkills(ComboBox s1, ComboBox s2, ComboBox s3, ComboBox s4)
        {
            if ((s1.Text != s2.Text && s1.Text != s3.Text && s1.Text != s4.Text) && (s2.Text != s3.Text && s2.Text != s4.Text) && (s3.Text != s4.Text))
                return true; 
            else
                return false;
        }

        protected void CategoriaSkill(int catskill, PictureBox fotoskill)
        {
            switch (catskill)
            {
                case 0:
                    fotoskill.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\Statskill.png");
                    break;
                case 1:
                    fotoskill.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\Fsatk.jpeg");
                    break;
                case 2:
                    fotoskill.Image = Image.FromFile(Directory.GetCurrentDirectory() + @"\Imagens" + @"\Spatk.jpg");
                    break;
            }
        }
        protected void AttStats(double IV, NumericUpDown lvl, Label stats) 
        {
            stats.Text = BattleRules.CalculateStat(IV, Convert.ToDouble(lvl.Value), Convert.ToDouble(stats.Text)).ToString();
        }
        protected int AttHP(double IV, NumericUpDown lvl, decimal hp)
        {
            return BattleRules.CalculateHp(IV, Convert.ToDouble(lvl.Value), hp);
        }

        protected decimal Ataque(NumericUpDown lvl, Label tipo1PokeP1, Label tipo2PokeP1, Label tipoHabilidadeP1, Label tipo1PokeP2, Label tipo2PokeP2, Label atackp1, Label defp2, Label podersk, Label atkbonus, Label defbonus, Form1 forms)
        {
            forms.critinv.Text = "0";
            Random random = new Random();
            int criticalRoll = random.Next(1, 100);
            if (criticalRoll <= 7)
                forms.critinv.Text = "1";
            int varianceRoll = random.Next(85, 101);
            DamageResult result = BattleRules.CalculateDamage(
                lvl.Value,
                tipo1PokeP1.Text,
                tipo2PokeP1.Text,
                tipoHabilidadeP1.Text,
                Convert.ToDecimal(atackp1.Text),
                Convert.ToDecimal(defp2.Text),
                Convert.ToDecimal(podersk.Text),
                Convert.ToDecimal(atkbonus.Text),
                Convert.ToDecimal(defbonus.Text),
                Vantagem(tipoHabilidadeP1, tipo1PokeP2, tipo2PokeP2),
                criticalRoll,
                varianceRoll);
            return result.Damage;
        }

        protected decimal Vantagem(Label tipoHabilidadeP1, Label tipo1PokeP2, Label tipo2PokeP2)
        {
            int idp1, id1p2, id2p2 = 0;
            DataBaseManager PokeMDF = new DataBaseManager("Pokemon");
            DataTable t1 = PokeMDF.ConsultarBanco($"SELECT ID FROM Tipos WHERE Nome = '{tipoHabilidadeP1.Text}'");
            DataTable t2 = PokeMDF.ConsultarBanco($"SELECT ID FROM Tipos WHERE Nome = '{tipo1PokeP2.Text}'");
            DataTable t3 = PokeMDF.ConsultarBanco($"SELECT ID FROM Tipos WHERE Nome = '{tipo2PokeP2.Text}'");
            idp1 = Convert.ToInt32(t1.Rows[0]["ID"]);
            id1p2 = Convert.ToInt32(t2.Rows[0]["ID"]);
            if(t3.Rows.Count>0)
                id2p2 = Convert.ToInt32(t3.Rows[0]["ID"]);
            DataTable TestImune = PokeMDF.ConsultarBanco($"SELECT * FROM Nulo WHERE Origem = {idp1} and Destino = {id1p2} or Origem = {idp1} and Destino = {id2p2}");
            if (TestImune.Rows.Count >= 1)
                return BattleRules.CalculateTypeEffectiveness(TestImune.Rows.Count, 0, 0);
            DataTable Desvantagem = PokeMDF.ConsultarBanco($"SELECT * FROM Perde WHERE Origem = {idp1} and Destino = {id1p2} or Origem = {idp1} and Destino = {id2p2}");
            if (Desvantagem.Rows.Count > 1)
                return BattleRules.CalculateTypeEffectiveness(0, Desvantagem.Rows.Count, 0);
            DataTable Vantagem = PokeMDF.ConsultarBanco($"SELECT * FROM Vence WHERE Origem = {idp1} and Destino = {id1p2} or Origem = {idp1} and Destino = {id2p2}");
            return BattleRules.CalculateTypeEffectiveness(0, Desvantagem.Rows.Count, Vantagem.Rows.Count);
        }
    }
}
