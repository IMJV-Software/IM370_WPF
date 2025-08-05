using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

//using System.Linq;
using System.Text;

namespace MITUserAccounts//MitLib.Modules.UserAccount.Services
{
    [Serializable()]
    public class User : ISerializable
    {
        public USER_TYPE m_nAccountType;
        public string m_strUserName;
        public string m_strPassword;

        public enum USER_TYPE
        {
            USER_INVALID = 10,
            USER_OPERATOR = 0,
            USER_PRODUCTION = 11,
            USER_TECHNICIAN = 1,
            USER_ENGINEER = 2,
            USER_SUPERVISOR = 12,// engineer that can manage all engineer/technician/operator's accounts
            USER_SERVICE = 13,
            USER_SUPERUSER = 3,// service man that can manage all user's accounts
        };

        //Default constructor
        public User()
        {
            m_nAccountType = 0;
            m_strUserName = "";
            m_strPassword = "";
        }

        //Deserialization constructor.
        public User(SerializationInfo info, StreamingContext ctxt)
        {
            m_nAccountType = (USER_TYPE)info.GetValue("AccountType", typeof(USER_TYPE));
            m_strUserName = (string)info.GetValue("UserName", typeof(string));
            m_strPassword = (string)info.GetValue("Password", typeof(string));
        }

        // serialize method
        public void GetObjectData(SerializationInfo info, StreamingContext ctxt)
        {
            info.AddValue("AccountType", m_nAccountType);
            info.AddValue("UserName", m_strUserName);
            info.AddValue("Password", m_strPassword);
        }

        public string GetUserTypeString(USER_TYPE nUserType)
        {
            switch (nUserType)
            {
                case USER_TYPE.USER_INVALID:
                    return "Invalid";

                case USER_TYPE.USER_OPERATOR:
                    return "Operator";

                case USER_TYPE.USER_PRODUCTION:
                    return "Production";

                case USER_TYPE.USER_TECHNICIAN:
                    return "Technician";

                case USER_TYPE.USER_ENGINEER:
                    return "Engineer";

                case USER_TYPE.USER_SUPERVISOR:
                    return "Supervisor";

                case USER_TYPE.USER_SERVICE:
                    return "Service";

                case USER_TYPE.USER_SUPERUSER:
                    return "SuperUser";

                default:
                    return "Invalid";
            }
        }

        public USER_TYPE GetUserTypeEnum(String strUserType)
        {
            switch (strUserType)
            {
                case "Operator":
                    return USER_TYPE.USER_OPERATOR;

                case "Production":
                    return USER_TYPE.USER_PRODUCTION;

                case "Technician":
                    return USER_TYPE.USER_TECHNICIAN;

                case "Engineer":
                    return USER_TYPE.USER_ENGINEER;

                case "Supervisor":
                    return USER_TYPE.USER_SUPERVISOR;

                case "Service":
                    return USER_TYPE.USER_SERVICE;

                case "SuperUser":
                    return USER_TYPE.USER_SUPERUSER;

                default:
                    return USER_TYPE.USER_OPERATOR;
            }
        }

        public void EncryptPassword(ref string strPassword)
        {
            char cKey1 = (char)0x55;
            char cKey2 = (char)0x5A;

            char[] m_cPassword = strPassword.ToCharArray();

            for (int i = 0; i < m_cPassword.Length; i++)
            {
                m_cPassword[i] = (char)(m_cPassword[i] ^ cKey1 ^ cKey2);
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(m_cPassword);
            strPassword = sb.ToString();
        }
    }

    [Serializable()]
    public class UserListToSerialize : ISerializable
    {
        private List<User> m_userList;

        public List<User> UserList
        {
            get { return this.m_userList; }
            set { this.m_userList = value; }
        }

        public UserListToSerialize()
        {
        }

        public UserListToSerialize(SerializationInfo info, StreamingContext ctxt)
        {
            this.m_userList = (List<User>)info.GetValue("Users", typeof(List<User>));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext ctxt)
        {
            info.AddValue("Users", this.m_userList);
        }
    }
}