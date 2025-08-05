using MitLib.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

//using System.Linq;

namespace MITUserAccounts//MitLib.Modules.UserAccount.Services
{
    public class UserManager
    {
        //public const string USERS_DATA_FILE = "d:\\Machine\\Database\\users.dat";
        public const string USERS_DATA_FILE = "d:\\Machine\\Database\\users_gui.mdb";

        private List<User> m_userList = new List<User>();
        private List<User> m_userImportList = new List<User>();

        // CODE TO DESERIALIZE HERE

        public void UpdateList()
        {
            Stream stream = File.Open(USERS_DATA_FILE, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.Length <= 0)
            {
                stream.Close();
            }
            else
            {
                UserListToSerialize list = new UserListToSerialize();
                try
                {
                    // work around for serialized file that is serialized by
                    AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(CurrentDomain_AssemblyResolve);
                    list = (UserListToSerialize)bformatter.Deserialize(stream);
                    m_userList = list.UserList;
                }
                catch (Exception e)
                {
                    Console.WriteLine("UserListException: ", e.Message);
                    this.Log().ErrorFormat("UserListException: ", e.Message);
                }
                AppDomain.CurrentDomain.AssemblyResolve -= new ResolveEventHandler(CurrentDomain_AssemblyResolve);
                stream.Close();
            }
        }

        private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            try
            {
                if (args.Name == "MY ASSEMBLY NAME")
                {
                    //Load my Assembly
                    Assembly assem = Assembly.LoadFrom("MY ASSEMBLY PATH");
                    if (assem != null)
                        return assem;
                }
            }
            catch {; }

            return Assembly.GetExecutingAssembly();
        }

        public int ImportList(string strFilename)
        {
            Stream stream = File.Open(strFilename, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.Length <= 0)
            {
                stream.Close();
                return 0;
            }
            else
            {
                UserListToSerialize list = new UserListToSerialize();

                try
                {
                    list = (UserListToSerialize)bformatter.Deserialize(stream);
                    m_userImportList = list.UserList;
                    stream.Close();
                    return 1;
                }
                catch (SerializationException se)
                {
                    // invalid file format
                    Console.WriteLine("UserImportListException: ", se.Message);
                    this.Log().ErrorFormat("UserImportListException: ", se.Message);
                    return 2;
                }
            }
        }

        public bool AddUser(User addUser)
        {
            UpdateList();

            // check if user alrady exists
            int nIndex = 0;
            if (IsUserExist(addUser, ref nIndex))
            {
                return false;
            }

            Stream stream = File.Open(USERS_DATA_FILE, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.CanWrite == true && m_userList != null)
            {
                // encrypt password
                addUser.EncryptPassword(ref addUser.m_strPassword);

                m_userList.Add(addUser);

                UserListToSerialize userList = new UserListToSerialize();
                userList.UserList = m_userList;

                bformatter.Serialize(stream, userList);
                stream.Close();
                return true;
            }
            else
            {
                stream.Close();
                return false;
            }
        }

        public bool IsUserExist(User CheckUser, ref int nIndex)
        {
            UpdateList();

            if (m_userList != null && m_userList.Count > 0)
            {
                for (int i = 0; i < m_userList.Count; i++)
                {
                    if (m_userList[i].m_strUserName == CheckUser.m_strUserName)
                    {
                        nIndex = i;
                        return true;
                    }
                }
            }
            return false;
        }

        public List<User> GetUserList()
        {
            UpdateList();
            return m_userList;
        }

        public bool DeleteUser(User deleteUser)
        {
            UpdateList();

            // check if user alrady exists
            int nIndex = 0;
            if (!IsUserExist(deleteUser, ref nIndex))
            {
                return false;
            }

            Stream stream = File.Open(USERS_DATA_FILE, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.CanWrite == true && m_userList != null)
            {
                m_userList.RemoveAt(nIndex);

                UserListToSerialize userList = new UserListToSerialize();
                userList.UserList = m_userList;

                bformatter.Serialize(stream, userList);
                stream.Close();
                return true;
            }
            else
            {
                stream.Close();
                return false;
            }
        }

        public bool AuthenticateUser(User User)
        {
            UpdateList();

            // check if user alrady exists
            int nIndex = 0;
            if (!IsUserExist(User, ref nIndex))
            {
                return false;
            }

            // check user password
            User.EncryptPassword(ref User.m_strPassword);
            if (m_userList[nIndex].m_strPassword != User.m_strPassword)
            {
                return false;
            }

            User.m_nAccountType = m_userList[nIndex].m_nAccountType;
            return true;
        }

        public bool EditUser(User ExistingUser, User EditedUser)
        {
            UpdateList();

            // check if user alrady exists
            int nIndex = 0;
            if (!IsUserExist(ExistingUser, ref nIndex))
            {
                return false;
            }

            Stream stream = File.Open(USERS_DATA_FILE, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.CanWrite == true && m_userList != null)
            {
                m_userList.RemoveAt(nIndex);
                m_userList.Insert(nIndex, EditedUser);

                UserListToSerialize userList = new UserListToSerialize();
                userList.UserList = m_userList;

                bformatter.Serialize(stream, userList);
                stream.Close();
                return true;
            }
            else
            {
                stream.Close();
                return false;
            }
        }

        public void OverwriteList()
        {
            m_userList = m_userImportList;

            Stream stream = File.Open(USERS_DATA_FILE, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.CanWrite == true && m_userList != null)
            {
                UserListToSerialize userList = new UserListToSerialize();
                userList.UserList = m_userList;

                bformatter.Serialize(stream, userList);
            }
            stream.Close();
        }

        public bool ExportList(string strFilename)
        {
            Stream stream = File.Open(strFilename, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BinaryFormatter bformatter = new BinaryFormatter();

            if (stream.CanWrite == true && m_userList != null)
            {
                UserListToSerialize userList = new UserListToSerialize();
                userList.UserList = m_userList;

                bformatter.Serialize(stream, userList);
            }
            stream.Close();
            return true;
        }
    }
}