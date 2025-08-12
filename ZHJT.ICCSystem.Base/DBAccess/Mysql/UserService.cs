using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.Common;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public class UserService
    {
        private MysqlHelper<UserEntity> _mysqlHelper = new MysqlHelper<UserEntity>();
        public List<UserEntity> QueryAll()
        {
            return _mysqlHelper.TbQuery();
        }       
        
        public UserEntity QueryByLoginNamePwd(string loginName ,string pwd)
        {
            //return _mysqlHelper.dbClient.SqlQueryable<UserEntity>($"select * from t_jk_user where loginname='{loginName}' and loginPwd=password('{pwd}')").First();
            string enpwd = EncryptTool.EncryptStringToBase64(pwd);
            
            //return _mysqlHelper.dbClient.Queryable<UserEntity>().Where(x=>(x.LoginName.Equals(loginName)&&x.LoginPwd.Equals(enpwd))).ToList().FirstOrDefault();
            return _mysqlHelper.TbQuery().Where(x=>(x.LoginName.Equals(loginName)&&x.LoginPwd.Equals(enpwd))).ToList().FirstOrDefault();

            //List <teacher> list1 = db.SqlQuery<teacher>("select * from teacher where tsex=@tsex", new { tsex = "女" });
        }

        public UserEntity QueryByLoginName(string loginName)
        {
            //return _mysqlHelper.dbClient.SqlQueryable<UserEntity>($"select * from t_jk_user where loginname='{loginName}' and loginPwd=password('{pwd}')").First();
          

            //return _mysqlHelper.dbClient.Queryable<UserEntity>().Where(x => (x.LoginName.Equals(loginName) )).ToList().FirstOrDefault();
            return _mysqlHelper.TbQuery().Where(x => (x.LoginName.Equals(loginName) )).ToList().FirstOrDefault();

            //List <teacher> list1 = db.SqlQuery<teacher>("select * from teacher where tsex=@tsex", new { tsex = "女" });
        }

        public UserEntity QueryById(string userid)
        {
            
            //return _mysqlHelper.dbClient.Queryable<UserEntity>().Where(x => (x.UserCode.Equals(userid))).ToList().FirstOrDefault();
            return _mysqlHelper.TbQuery().Where(x => (x.UserCode.Equals(userid))).ToList().FirstOrDefault();

            //List <teacher> list1 = db.SqlQuery<teacher>("select * from teacher where tsex=@tsex", new { tsex = "女" });
        } 
        public List<UserEntity> QueryByRole(bool isAdmin)
        {
            
            //return _mysqlHelper.dbClient.Queryable<UserEntity>().Where(x=>(x.IsAdmin==(isAdmin?1:0))).ToList();
            return _mysqlHelper.TbQuery().Where(x=>(x.IsAdmin==(isAdmin?1:0))).ToList();

            //List <teacher> list1 = db.SqlQuery<teacher>("select * from teacher where tsex=@tsex", new { tsex = "女" });
        }        
        
        public int Insert(UserEntity user)
        {
            user.LoginPwd = EncryptTool.EncryptStringToBase64(user.LoginPwd);

            return _mysqlHelper.TbInsert(user);
           
        }

        public int UpdatePwd(UserEntity user)
        {
            user.LoginPwd = EncryptTool.EncryptStringToBase64(user.LoginPwd);
            return _mysqlHelper.TbUpdate(user);
        }        
        
        public int UpdateIsFrozen(UserEntity user)
        {
            return _mysqlHelper.TbUpdate(user);
        }

       
        //public string[] QueryAllAlarmVarId()
        //{
        //    return _mysqlHelper.dbClient.Queryable<UserEntity>().Select(x => x.IsFrozen).ToArray();
        //}S
    }
}
