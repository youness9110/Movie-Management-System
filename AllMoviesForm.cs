using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp393
{
    public partial class AllMoviesForm : Form
    {
        public AllMoviesForm()
        {
            InitializeComponent();
        }

        private void link_Fury_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string FuryLink = "https://theflixertv.to/watch-movie/watch-fury-full-19576.5297647";
            try
            {
                Process.Start(FuryLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Fury_Click(object sender, EventArgs e)
        {
            string FuryLink = "https://theflixertv.to/watch-movie/watch-fury-full-19576.5297647";
            try
            {
                Process.Start(FuryLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Lucy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string LucyLink = "https://theflixertv.to/watch-movie/watch-lucy-full-19155.5349478";
            try
            {
                Process.Start(LucyLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Lucy_Click(object sender, EventArgs e)
        {
            string LucyLink = "https://theflixertv.to/watch-movie/watch-lucy-full-19155.5349478";
            try
            {
                Process.Start(LucyLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheGift_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheGiftLink = "https://theflixertv.to/watch-movie/watch-the-gift-full-16857.5302348";
            try
            {
                Process.Start(TheGiftLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void pictureTheGift_Click(object sender, EventArgs e)
        {
            string TheGiftLink = "https://theflixertv.to/watch-movie/watch-the-gift-full-16857.5302348";
            try
            {
                Process.Start(TheGiftLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_KingKong_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string KingKongLink = "https://theflixertv.to/watch-movie/watch-king-kong-full-19256.5298211";
            try
            {
                Process.Start(KingKongLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_KingKong_Click(object sender, EventArgs e)
        {
            string KingKongLink = "https://theflixertv.to/watch-movie/watch-king-kong-full-19256.5298211";
            try
            {
                Process.Start(KingKongLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_GrownUps_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string GrownUpsLink = "https://theflixertv.to/watch-movie/watch-grown-ups-full-17500.5301352";
            try
            {
                Process.Start(GrownUpsLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_GrownUps_Click(object sender, EventArgs e)
        {
            string GrownUpsLink = "https://theflixertv.to/watch-movie/watch-grown-ups-full-17500.5301352";
            try
            {
                Process.Start(GrownUpsLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_JohnWick_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string JohnWickLink = "https://theflixertv.to/watch-movie/watch-john-wick-full-19789.5297287";
            try
            {
                Process.Start(JohnWickLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_JohnWick_Click(object sender, EventArgs e)
        {
            string JohnWickLink = "https://theflixertv.to/watch-movie/watch-john-wick-full-19789.5297287";
            try
            {
                Process.Start(JohnWickLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheBeekeeper_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheBeekeeperLink = "https://theflixertv.to/watch-movie/watch-the-beekeeper-full-104821.10221649";
            try
            {
                Process.Start(TheBeekeeperLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheBeekeeper_Click(object sender, EventArgs e)
        {
            string TheBeekeeperLink = "https://theflixertv.to/watch-movie/watch-the-beekeeper-full-104821.10221649";
            try
            {
                Process.Start(TheBeekeeperLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Luck_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string LuckLink = "https://theflixertv.to/watch-movie/watch-luck-full-85617.8840886";
            try
            {
                Process.Start(LuckLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Luck_Click(object sender, EventArgs e)
        {
            string LuckLink = "https://theflixertv.to/watch-movie/watch-luck-full-85617.8840886";
            try
            {
                Process.Start(LuckLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Clown_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string ClownLink = "https://theflixertv.to/watch-movie/watch-clown-full-9932.5312833";
            try
            {
                Process.Start(ClownLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Clown_Click(object sender, EventArgs e)
        {
            string ClownLink = "https://theflixertv.to/watch-movie/watch-clown-full-9932.5312833";
            try
            {
                Process.Start(ClownLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheMeg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheMegLink = "https://theflixertv.to/watch-movie/watch-the-meg-full-19787.5297269";
            try
            {
                Process.Start(TheMegLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheMeg_Click(object sender, EventArgs e)
        {
            string TheMegLink = "https://theflixertv.to/watch-movie/watch-the-meg-full-19787.5297269";
            try
            {
                Process.Start(TheMegLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_FreeGuy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string FreeGuyLink = "https://theflixertv.to/watch-movie/watch-free-guy-full-66987.4820914";
            try
            {
                Process.Start(FreeGuyLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_FreeGuy_Click(object sender, EventArgs e)
        {
            string FreeGuyLink = "https://theflixertv.to/watch-movie/watch-free-guy-full-66987.4820914";
            try
            {
                Process.Start(FreeGuyLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheConjuring_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheConjuringLink = "https://theflixertv.to/watch-movie/watch-the-conjuring-full-19532.5297707";
            try
            {
                Process.Start(TheConjuringLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheConjuring_Click(object sender, EventArgs e)
        {
            string TheConjuringLink = "https://theflixertv.to/watch-movie/watch-the-conjuring-full-19532.5297707";
            try
            {
                Process.Start(TheConjuringLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Insidious_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string InsidiousLink = "https://theflixertv.to/watch-movie/watch-insidious-full-18834.5298937";
            try
            {
                Process.Start(InsidiousLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Insidious_Click(object sender, EventArgs e)
        {
            string InsidiousLink = "https://theflixertv.to/watch-movie/watch-insidious-full-18834.5298937";
            try
            {
                Process.Start(InsidiousLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheGentlemen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheGentlemenLink = "https://theflixertv.to/watch-movie/watch-the-gentlemen-full-59074.5418538";
            try
            {
                Process.Start(TheGentlemenLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheGentlemen_Click(object sender, EventArgs e)
        {
            string TheGentlemenLink = "https://theflixertv.to/watch-movie/watch-the-gentlemen-full-59074.5418538";
            try
            {
                Process.Start(TheGentlemenLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Extraction_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string ExtractionLink = "https://theflixertv.to/watch-movie/watch-extraction-full-49185.5440297";
            try
            {
                Process.Start(ExtractionLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Extraction_Click(object sender, EventArgs e)
        {
            string ExtractionLink = "https://theflixertv.to/watch-movie/watch-extraction-full-49185.5440297";
            try
            {
                Process.Start(ExtractionLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_WarDogs_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string WarDogsLink = "https://theflixertv.to/watch-movie/watch-war-dogs-full-18557.5299429";
            try
            {
                Process.Start(WarDogsLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_WarDogs_Click(object sender, EventArgs e)
        {
            string WarDogsLink = "https://theflixertv.to/watch-movie/watch-war-dogs-full-18557.5299429";
            try
            {
                Process.Start(WarDogsLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Annabelle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string AnnabelleLink = "https://theflixertv.to/watch-movie/watch-annabelle-full-17836.5300731";
            try
            {
                Process.Start(AnnabelleLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Annabelle_Click(object sender, EventArgs e)
        {
            string AnnabelleLink = "https://theflixertv.to/watch-movie/watch-annabelle-full-17836.5300731";
            try
            {
                Process.Start(AnnabelleLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_OrionDark_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string OrionDarkLink = "https://theflixertv.to/watch-movie/watch-orion-and-the-dark-full-105823.10277353";
            try
            {
                Process.Start(OrionDarkLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_OrionDark_Click(object sender, EventArgs e)
        {
            string OrionDarkLink = "https://theflixertv.to/watch-movie/watch-orion-and-the-dark-full-105823.10277353";
            try
            {
                Process.Start(OrionDarkLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheFamilyPlan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheFamilyPlanLink = "https://theflixertv.to/watch-movie/watch-the-family-plan-full-103846.10171885";
            try
            {
                Process.Start(TheFamilyPlanLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheFamilyPlan_Click(object sender, EventArgs e)
        {
            string TheFamilyPlanLink = "https://theflixertv.to/watch-movie/watch-the-family-plan-full-103846.10171885";
            try
            {
                Process.Start(TheFamilyPlanLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_Upgraded_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string UpgradedLink = "https://theflixertv.to/watch-movie/watch-upgraded-full-106033.10292668";
            try
            {
                Process.Start(UpgradedLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_Upgraded_Click(object sender, EventArgs e)
        {
            string UpgradedLink = "https://theflixertv.to/watch-movie/watch-upgraded-full-106033.10292668";
            try
            {
                Process.Start(UpgradedLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_It_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string ItLink = "https://theflixertv.to/watch-movie/watch-it-full-19320.5352136";
            try
            {
                Process.Start(ItLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_It_Click(object sender, EventArgs e)
        {
            string ItLink = "https://theflixertv.to/watch-movie/watch-it-full-19320.5352136";
            try
            {
                Process.Start(ItLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheVisit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheVisitLink = "https://theflixertv.to/watch-movie/watch-the-visit-full-18908.5298838";
            try
            {
                Process.Start(TheVisitLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheVisit_Click(object sender, EventArgs e)
        {
            string TheVisitLink = "https://theflixertv.to/watch-movie/watch-the-visit-full-18908.5298838";
            try
            {
                Process.Start(TheVisitLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_WorldWarZ_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string WorldWarZLink = "https://theflixertv.to/watch-movie/watch-world-war-z-full-19319.5298058";
            try
            {
                Process.Start(WorldWarZLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_WorldWarZ_Click(object sender, EventArgs e)
        {
            string WorldWarZLink = "https://theflixertv.to/watch-movie/watch-world-war-z-full-19319.5298058";
            try
            {
                Process.Start(WorldWarZLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void link_TheGrayMan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string TheGrayManLink = "https://theflixertv.to/watch-movie/watch-the-gray-man-full-84891.8799039";
            try
            {
                Process.Start(TheGrayManLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }

        private void picture_TheGrayMan_Click(object sender, EventArgs e)
        {
            string TheGrayManLink = "https://theflixertv.to/watch-movie/watch-the-gray-man-full-84891.8799039";
            try
            {
                Process.Start(TheGrayManLink);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open link: " + ex.Message);
            }
        }
    }
}

