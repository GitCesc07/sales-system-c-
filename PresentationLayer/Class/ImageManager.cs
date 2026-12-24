using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PresentationLayer.Class
{
    public static class ImageManager
    {
        private static readonly string basePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Empresa",
            "POS",
            "Images"
            );

        public static string SaveImage(string sourcePath, string folder)
        {            
            string destinationFolder = Path.Combine(basePath, folder);
            Directory.CreateDirectory(destinationFolder);
            string extension = Path.GetExtension(sourcePath);
            string fileName = $"{Guid.NewGuid()}{extension}";

            string destinationPath = Path.Combine(destinationFolder, fileName);

            File.Copy(sourcePath, destinationPath, true);

            return Path.Combine(folder, fileName);
        }

        public static void DeleteImage(string relativePath)
        {
            string fullPath = Path.Combine(basePath, relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public static string GetImagePath(string relativePath)
        {
            return Path.Combine(basePath, relativePath);
        }

        public static byte[] ConvertToImage(PictureBox pictureBoxFoto)
        {
            System.IO.MemoryStream memoryStream = new System.IO.MemoryStream();
            pictureBoxFoto.Image.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
            return memoryStream.GetBuffer();
        }
        public static Image ByteToImage(byte[] igamebytes)
        {
            MemoryStream ms = new MemoryStream();
            ms.Write(igamebytes, 0, igamebytes.Length);
            Image image = new Bitmap(ms);

            return image;
        }
        public static string FnOpenImage(PictureBox pictureBoxFoto)
        {
            string fileName = "";
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;
            dialog.Title = ClassRepeat.MessageShow;
            dialog.InitialDirectory = "";
            dialog.Filter = "JPG,JPEG(*.jpg)(*.jpeg)|*.jpg;*.jpeg|PNG(*.png)|*.png";
            #region Acceso de todos los archivos
            //Todos los archivos(*.*) | *.* 
            #endregion
            DialogResult result = dialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                pictureBoxFoto.Image = Image.FromFile(dialog.FileName);
                fileName = dialog.FileName;
            }

            return fileName;
        }
        public static string FnDragDropPictureBox(object sender, DragEventArgs e, PictureBox pictureBoxImagen)
        {
            string fileName = "";
            var Data = e.Data.GetData(DataFormats.FileDrop);
            if (Data != null)
            {
                var Filenames = Data as string[];
                if (Filenames.Length > 0)
                    pictureBoxImagen.Image = Image.FromFile(Filenames[0]);
                fileName = Filenames[0];
            }

            return fileName;
        }
        public static void FnCopyPictureBox(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }
}
