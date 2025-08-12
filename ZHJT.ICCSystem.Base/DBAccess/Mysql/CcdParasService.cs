using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql
{
    public  class CcdParasService
    {

        private MysqlHelper<CcdParasEntity> mysqlHelper = new MysqlHelper<CcdParasEntity>();
        private MysqlHelper<CcdParasListEntity> mysqlHelper2 = new MysqlHelper<CcdParasListEntity>();


        public List<CcdParasEntity> GetCcdParasByLoginName(string loginName)
        {
            //List< CcdParasEntity > list = mysqlHelper.dbClient.Queryable<CcdParasEntity>().Where(p => p.LoginName == loginName).ToList();
            List< CcdParasEntity > list = mysqlHelper.TbQuery().Where(p => p.LoginName == loginName).ToList();
            if (list!=null && list.Count > 0)
            {
                return list;
            }
            else
            {
                return mysqlHelper.TbQuery().Where(p => p.LoginName == "default").ToList(); 
            }
        }

        public int MerageCcdParas(CcdParasEntity entity)
        {
            string  loginName = entity.LoginName;

            List<CcdParasEntity> list = mysqlHelper.TbQuery().Where(p => p.LoginName == loginName).ToList();
            if (list != null && list.Count > 0)
            {
                entity.Uid = list[0].Uid;
                return mysqlHelper.TbUpdate(entity);
            }
            else
            {

                return  mysqlHelper.TbInsert(entity);
            }
        }

        public List<CcdParasListEntity> QueryAllCcdParasListByLangugeType(int languageType)
        {
            return mysqlHelper2.TbQuery().Where(p => p.LanguageType == languageType).ToList();
        }
    }
}
