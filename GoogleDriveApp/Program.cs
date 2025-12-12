
using GoogleDriveManipulation;

namespace GoogleDriveApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            //----------Upload Block---------------
            /*var gu = GoogleUploader.Upload(args[0], args[1], args[2]);
            await gu;*/

            //----------ListBlock------------------
            /* var gd = GoogleDownloader.DownloadList(args[0]).Result;
                 foreach (string item in gd.list.Keys)
                 {
                     string item1 = item+" "+ gd.list[item]+ " ";
                     Console.Write(item1);
                 }*/

            //----------DownLoadBlock----------------

            var gd = GoogleDownloader.DownloadFile(args[0], args[1], args[2]);
            await gd;
            
        }
    }
}
