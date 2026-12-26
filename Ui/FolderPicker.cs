/*
 * Arise - RTM (GTA V 1.57) - FR
 * Copyright (C) 2026 Zitoune
 *
 * Ce fichier fait partie du fork et est distribué sous GNU GPL v3 (voir LICENSE).
 */

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Arise_RTM
{
    /// <summary>
    /// Sélection de dossier via l'API moderne IFileOpenDialog (Windows Vista et plus récent).
    /// Rendu identique au SaveFileDialog/OpenFileDialog : panneau latéral avec raccourcis,
    /// barre d'adresse, aperçu style Explorateur. Remplace FolderBrowserDialog (vieille
    /// boîte arborescente Windows XP) pour garder une UI cohérente.
    /// </summary>
    internal static class FolderPicker
    {
        /// <summary>
        /// Affiche la boîte de sélection de dossier et retourne le chemin choisi,
        /// ou null si l'utilisateur a annulé.
        /// </summary>
        /// <param name="owner">Fenêtre parent (pour modalité correcte); peut être null.</param>
        /// <param name="title">Titre de la boîte.</param>
        /// <param name="initialDirectory">Dossier pré-sélectionné si existant; sinon ignoré.</param>
        public static string Pick(IWin32Window owner, string title, string initialDirectory)
        {
            IFileOpenDialog dialog = (IFileOpenDialog)new FileOpenDialog();
            try
            {
                uint current;
                dialog.GetOptions(out current);
                dialog.SetOptions(current | FOS_PICKFOLDERS | FOS_FORCEFILESYSTEM | FOS_PATHMUSTEXIST);

                if (!string.IsNullOrEmpty(title))
                    dialog.SetTitle(title);

                if (!string.IsNullOrEmpty(initialDirectory) && Directory.Exists(initialDirectory))
                {
                    IShellItem start;
                    if (SHCreateItemFromParsingName(initialDirectory, IntPtr.Zero,
                            typeof(IShellItem).GUID, out start) == 0 && start != null)
                    {
                        dialog.SetFolder(start);
                    }
                }

                IntPtr ownerHandle = owner != null ? owner.Handle : IntPtr.Zero;
                if (dialog.Show(ownerHandle) != 0)
                    return null;

                IShellItem result;
                dialog.GetResult(out result);
                string path;
                result.GetDisplayName(SIGDN_FILESYSPATH, out path);
                return path;
            }
            finally
            {
                Marshal.ReleaseComObject(dialog);
            }
        }

        // ---- Interop COM : constantes, DllImport et interfaces ------------------------

        private const uint FOS_PICKFOLDERS     = 0x00000020;
        private const uint FOS_FORCEFILESYSTEM = 0x00000040;
        private const uint FOS_PATHMUSTEXIST   = 0x00000800;
        private const uint SIGDN_FILESYSPATH   = 0x80058000;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = true)]
        private static extern int SHCreateItemFromParsingName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            IntPtr pbc,
            [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
            out IShellItem ppv);

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        private class FileOpenDialog { }

        // IFileOpenDialog hérite de IFileDialog qui hérite de IModalWindow. En COM-interop
        // .NET il faut aplatir toutes les méthodes dans l'ordre de la vtable. L'ordre est
        // critique : ne pas réordonner.
        [ComImport, Guid("D57C7288-D4AD-4768-BE02-9D969532D960"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IFileOpenDialog
        {
            // IModalWindow
            [PreserveSig] int Show(IntPtr parent);
            // IFileDialog
            void SetFileTypes(uint cFileTypes, IntPtr rgFilterSpec);
            void SetFileTypeIndex(uint iFileType);
            void GetFileTypeIndex(out uint piFileType);
            void Advise(IntPtr pfde, out uint pdwCookie);
            void Unadvise(uint dwCookie);
            void SetOptions(uint fos);
            void GetOptions(out uint fos);
            void SetDefaultFolder(IShellItem psi);
            void SetFolder(IShellItem psi);
            void GetFolder(out IShellItem ppsi);
            void GetCurrentSelection(out IShellItem ppsi);
            void SetFileName([MarshalAs(UnmanagedType.LPWStr)] string pszName);
            void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string pszName);
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string pszTitle);
            void SetOkButtonLabel([MarshalAs(UnmanagedType.LPWStr)] string pszText);
            void SetFileNameLabel([MarshalAs(UnmanagedType.LPWStr)] string pszLabel);
            void GetResult(out IShellItem ppsi);
            void AddPlace(IShellItem psi, uint fdap);
            void SetDefaultExtension([MarshalAs(UnmanagedType.LPWStr)] string pszDefaultExtension);
            void Close(int hr);
            void SetClientGuid(ref Guid guid);
            void ClearClientData();
            void SetFilter(IntPtr pFilter);
            // IFileOpenDialog propres
            void GetResults(out IntPtr ppenum);
            void GetSelectedItems(out IntPtr ppsai);
        }

        [ComImport, Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItem
        {
            void BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
            void GetParent(out IShellItem ppsi);
            void GetDisplayName(uint sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
            void GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
            void Compare(IShellItem psi, uint hint, out int piOrder);
        }
    }
}
