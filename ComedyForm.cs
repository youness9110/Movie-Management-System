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
    public partial class ComedyForm : Form
    {
        public ComedyForm()
        {
            InitializeComponent();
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
    }
}

