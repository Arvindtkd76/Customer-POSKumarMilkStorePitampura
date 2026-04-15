using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.Models;
using PointOfSale.DataContext;
using System.IO;

namespace PointOfSale
{
    public partial class SaveDataToDatabase : Form
    {
        string fileName;
        List<MyPicture> list;
        public SaveDataToDatabase()
        {
            InitializeComponent();
        }

        byte[] ConvertImageToBinary(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
              //  img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                img.Save(ms, img.RawFormat);
                return ms.ToArray();
            }
        }

        byte[] ConvertFileNameToBinary(string fileName)
        {
            // Way 1
            Image i = Image.FromFile(fileName);
            using (MemoryStream ms = new MemoryStream())
            {
                //Directyly from file name
             //   i.Save(fileName);

                //Directly from file but with specific format
              //  i.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg);

                i.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }

            // Way 2

            return System.IO.File.ReadAllBytes(fileName);
        }

        Image ConvertBinaryToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }


        #region Old
        //private byte[] ConvertFileToByte(string path)
        //{
        //    byte[] data = null;
        //    FileInfo fInfo = new FileInfo(path);
        //    long numBytes = fInfo.Length;
        //    FileStream fStream = new FileStream(path, FileMode.Open, FileAccess.Read);
        //    BinaryReader br = new BinaryReader(fStream);
        //    data = br.ReadBytes((int)numBytes);
        //    return data;
        //}

        //private void save()
        //{
        //    byte[] b = ConvertFileToByte(pictureBox.ImageLocation);
        //}

        //private Image ConvertBytetoImage(byte[] photo)
        //{
        //    Image newImage;
        //    using (MemoryStream ms = new MemoryStream(photo, 0, photo.Length))
        //    {
        //        ms.Write(photo, 0, photo.Length);
        //        newImage = Image.FromStream(ms, true);
        //    }
        //    return newImage;
        //}

        //private void Fetch(byte[] image)
        //{
        //    pictureBox.Image = ConvertBytetoImage(image);
        //}
        #endregion


        private void listView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView.FocusedItem != null)
            {
                pictureBox.Image = ConvertBinaryToImage(list[listView.FocusedItem.Index].Data);
                lblFinename.Text = listView.FocusedItem.SubItems[0].Text;
            }
        }

     


        private async void btnSave_Click(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                MyPicture pic = new MyPicture() { FileName = fileName, Data = ConvertImageToBinary(pictureBox.Image) };
                context.MyPictures.Add(pic);
                await context.SaveChangesAsync();
                MessageBox.Show("You have been successfully saved.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JPEG|*.jpg", ValidateNames = true, Multiselect = false , Title= "Please Select a photo"})
            {
                if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    fileName = ofd.FileName;
                    lblFinename.Text = fileName;
                    pictureBox.Image = Image.FromFile(fileName);

                    // 2nd way to assign image to picturebox
                  //  pictureBox.ImageLocation = fileName;
                }

            }
        }

        
        private void btnLoad_Click(object sender, EventArgs e)
        {
            listView.Items.Clear();
            using (Context context = new Context())
            {
                list = context.MyPictures.ToList();
                foreach (MyPicture pic in list)
                {
                    ListViewItem item = new ListViewItem(pic.FileName);
                    listView.Items.Add(item);
                }

            }

        }
    }
}
