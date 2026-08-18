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
    public partial class HorrorForm : Form
    {
        public HorrorForm()
        {
            InitializeComponent();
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

        private void picture_TheGift_Click(object sender, EventArgs e)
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

        private void linkLabel7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
    }
}
