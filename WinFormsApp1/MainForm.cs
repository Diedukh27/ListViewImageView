using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private ImageList imgList;

        public MainForm()
        {
            InitializeComponent();

            
            imgList = new ImageList();
            imgList.ImageSize = new Size(128, 128);
            imgList.ColorDepth = ColorDepth.Depth32Bit;

            myLv.LargeImageList = imgList;

            btnChoose.Click += BtnChoose_Click;
        }

        private void BtnChoose_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadImagesFromFolder(dialog.SelectedPath);
            }
        }

        private void LoadImagesFromFolder(string folderPath)
        {
            myLv.Items.Clear();
            imgList.Images.Clear();

           
            string[] files = Directory.GetFiles(folderPath, "*.*")
                ?? Array.Empty<string>();

            var supported = new string[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

            int index = 0;

            foreach (var file in files)
            {
                string ext = Path.GetExtension(file).ToLower();

                if (Array.Exists(supported, e => e == ext))
                {
                    try
                    {
                        Image img = Image.FromFile(file);
                        imgList.Images.Add(img);

                        myLv.Items.Add(new ListViewItem(Path.GetFileName(file), index));
                        index++;
                    }
                    catch
                    {
                        
                    }
                }
            }
        }
    }
}
