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
    public partial class ActionForm : Form
    {
        public ActionForm()
        {
            InitializeComponent();
        }

        private void link_Fury_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string FuryLink = "https://theflixertv.to/watch-movie/watch-fury-full-19576.5297647";


            Process.Start(FuryLink);   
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

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void link_GrayMan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void linkLabel8_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
    }
}
