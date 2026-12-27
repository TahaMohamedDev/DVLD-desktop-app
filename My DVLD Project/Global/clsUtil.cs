using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace My_DVLD_Project
{
    internal class clsUtil
    {
        public static string GenerateGIUD()
        {
            return Guid.NewGuid().ToString();
        }

        public static bool CreateFolderIfDoseNotExists(string FolderPath)
        {

            if(!Directory.Exists(FolderPath))
            {
                try
                {
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;
                }
            }
            else
            {
                return true;
            }

        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string Extension = Path.GetExtension(sourceFile);
            string NewFileName = clsUtil.GenerateGIUD() + Extension;
            return NewFileName;
        }

        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            string DestinationFolder = "F:\\VS COMMUNITY\\DVLD Project\\Images Of People";

            if (!CreateFolderIfDoseNotExists(DestinationFolder))
                return false;

            string DestinationFile = Path.Combine(DestinationFolder ,ReplaceFileNameWithGUID(sourceFile));

            try
            {
                File.Copy(sourceFile, DestinationFile, true);

            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = DestinationFile;

            return true;
        }

        public static bool DeletePhoto(string PhotoPath)
        {

            if(!File.Exists(PhotoPath))
            {
                return true;
            }
            else
            {
                try
                {
                    File.Delete(PhotoPath);
                    return true;
                }
                catch
                {
                    return false;
                }
            }


        }


    }
}
