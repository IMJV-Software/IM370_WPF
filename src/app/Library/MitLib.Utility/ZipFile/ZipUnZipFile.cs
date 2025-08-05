namespace MitLib.Utility.ZipUnZipFile
{
    using Ionic.Zip;
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Windows;
    using System.Threading;

    public class ZipUnZipFile
    {
        private string _finalZipFile;

        public ZipUnZipFile()
        {
        }

        public bool IsZipDone(int timeoutSecond)
        {
            if (_finalZipFile == "")
            {
                return true;
            }

            int interval = 100;
            int count = (timeoutSecond * 1000) / interval;
            // tentatively check file exist
            for (int i = 0; i < count; i++)
            {
                if (File.Exists(_finalZipFile))
                {
                    return true;
                }
                //
                Thread.Sleep(interval);
            }

            return false;
        }

        public void CreateZipFile(string[] filenames, string zipfilename, string excludeParentPath = "")
        {
            string msg;
            msg = String.Format("Start Add to Zip File{0}.", zipfilename);
            Debug.WriteLine(msg);
            try
            {
                // 'using' statements guarantee the stream is closed properly which is a big source
                // of problems otherwise.  Its exception safe as well which is great.
                _finalZipFile = "";
                using (ZipOutputStream s = new ZipOutputStream(zipfilename))
                {
                    // to track last zipped file
                    _finalZipFile = zipfilename;
                    //
                    byte[] buffer = new byte[4096];

                    foreach (string file in filenames)
                    {
                        // Using GetFileName makes the result compatible with XP
                        // as the resulting path is not absolute.
                        var entry = new ZipEntry();
                        // Setup the entry data as required.

                        // Crc and size are handled by the library for seakable streams
                        // so no need to do them here.

                        // Could also use the last write time or similar for the file.
                        if (!String.IsNullOrEmpty(excludeParentPath))
                        {
                            // remove parent path to form relative address
                            string relFile = file.Replace(excludeParentPath, String.Empty);
                            entry = s.PutNextEntry(relFile);
                        }
                        else
                        {
                            // extract filename
                            entry = s.PutNextEntry(System.IO.Path.GetFileName(file));
                        }

                        using (FileStream fs = File.OpenRead(file))
                        {
                            // Using a fixed size buffer here makes no noticeable difference for output
                            // but keeps a lid on memory usage.
                            int sourceBytes;
                            do
                            {
                                sourceBytes = fs.Read(buffer, 0, buffer.Length);
                                s.Write(buffer, 0, sourceBytes);
                            } while (sourceBytes > 0);
                        }
                        msg = String.Format("Add File to zip:{0}", file);
                        Debug.WriteLine(msg);
                    }
                    // Close is important to wrap things up and unlock the file.
                    s.Close();
                }
            }
            catch (Exception ex)
            {
                msg = String.Format("Exception during processing zip file{0}", ex);
                Debug.WriteLine(msg);
                MessageBox.Show(msg);
                return;
                // No need to rethrow the exception as for our purposes its handled.
            }
            msg = String.Format("After save to Zip File{0}.", zipfilename);
            Debug.WriteLine(msg);
        }

        public void ExtractZipFile(string zipToUnpack, string unpackDirectory)
        {
            //  string zipToUnpack = "C1P3SML.zip";
            //  string unpackDirectory = "Extracted Files";
            string msg = String.Format("Start UnzipFile[{0}] to folder[{1}]", zipToUnpack, unpackDirectory);
            Debug.WriteLine(msg);
            try
            {
                using (ZipFile zip1 = ZipFile.Read(zipToUnpack))
                {
                    // here, we extract every entry, but we could extract conditionally
                    // based on entry name, size, date, checkbox status, etc.
                    foreach (ZipEntry e in zip1)
                    {
                        e.Extract(unpackDirectory, ExtractExistingFileAction.OverwriteSilently);
                    }
                }
            }
            catch (Exception ex)
            {
                msg = String.Format("Exception during processing unzip file{0}", ex);
                Debug.WriteLine(msg);
                MessageBox.Show(msg);
                // No need to rethrow the exception as for our purposes its handled.
                return;
            }
            msg = "Successfully done unzip to folder.";
            Debug.WriteLine(msg);
        }

        public void CreateZipFolder(string fileDirPath, string prefferedPath)
        {
            ProcessStartInfo p = new ProcessStartInfo();
            p.FileName = @"C:\Program Files\7-Zip\7z.exe";
            p.Arguments = "a \"" + prefferedPath + "\" \"" + fileDirPath + "\"";
            p.WindowStyle = ProcessWindowStyle.Hidden;
            Process x = Process.Start(p);
            x.WaitForExit();
            return;
        }
    }
}

