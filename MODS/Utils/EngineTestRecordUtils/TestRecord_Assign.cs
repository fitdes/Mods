using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MODS.Utils.EngineTestRecordUtils
{
    public static class TestRecord_Assign
    {
        //
        //test record
        //
        public static TestRecord TestRecord(TestRecord_TestRecord testRecord, TestEngContext context)
        {
            //engineer name
            string[] name = testRecord.Engineer.Split(new[] { ' ' }, 2);

            //init new test record entity and assign values
            var testRecordEntity = new TestRecord
            {
                TestTitle = testRecord.TestTitle,
                TestNo = testRecord.TestNo,
                WisNo = testRecord.WISNo,
                CellHours = testRecord.CellHours,
                EmployeeId = context.Employees
                    .Where(x => x.FirstName == name[0]
                        && x.LastName == name[1])
                    .Single()
                    .EmployeeId,
                EmsCalibration = testRecord.EMSCalibration,
                TestRecordDesc = testRecord.Description
            };
            //return
            return testRecordEntity;
        }
        //
        //oil sample
        //
        public static List<OilMeas> OilSample(List<TestRecord_OilSample> oilSamples, TestEngContext context)
        {
            //init new oilMeas entity
            List<OilMeas> oilSampleEntities = new List<OilMeas>();

            //assign values
            for (int i = 0; i < oilSamples.Count; i++)
            {
                //technician name
                string[] name = oilSamples[i].Technician.Split(new[] { ' ' }, 2);

                //assign values
                OilMeas oilMeas = new OilMeas
                {
                    OilBottleCode = oilSamples[i].BottleCode,
                    OilMeasType = oilSamples[i].Type,
                    OilSampleTaken = DateTime.Now.Add(oilSamples[i].TimeTaken.TimeOfDay),
                    OilMeasTestNo = oilSamples[i].TestNo,
                    EmployeeId = context.Employees
                    .Where(x => x.FirstName == name[0]
                        && x.LastName == name[1])
                    .Single()
                    .EmployeeId
                };

                oilSampleEntities.Add(oilMeas);
            }
            //return
            return oilSampleEntities;
        }
        //
        //oil service
        //
        public static Oil OilService(TestRecord_OilService oilService, int oilId, TestEngContext context)
        {
            //get existing oil from db
            var oilEntity = context.Oil
                .Where(x => x.OilId == oilId)
                .SingleOrDefault();

            //assign new values from form
            if (oilEntity != null)
            {
                //technician name
                string[] name = oilService.Technician.Split(new[] { ' ' }, 2);

                //assign values
                oilEntity.OilAdded = oilService.Added;
                oilEntity.OilRemoved = oilService.Removed;
                oilEntity.OilTestNo = oilService.TestNo;
                oilEntity.EmployeeId = context.Employees
                    .Where(x => x.FirstName == name[0]
                        && x.LastName == name[1])
                    .Single()
                    .EmployeeId;
            }
            //return
            return oilEntity;
        }
        //
        //eng health
        //
        public static EngHealth HealthCheck(TestRecord_EngHealth healthCheck, List<TestRecord_EngHealthCylData> cylDataList, TestEngContext context)
        {
            //init new engHealth entity and assign values
            EngHealth healthCheckEntity = new EngHealth
            {
                EngHealthTestNo = healthCheck.TestNo,
                EngHealthDesc = healthCheck.Description
            };

            //assign cyl data in loop
            for (int i = 1; i <= cylDataList.Count; i++)
            {
                //use reflection
                healthCheckEntity.GetType().GetProperty("PlugCond" + i).SetValue(healthCheckEntity, cylDataList[i - 1].PlugCond);
                healthCheckEntity.GetType().GetProperty("CompressCyl" + i).SetValue(healthCheckEntity, cylDataList[i - 1].CompPress);
                healthCheckEntity.GetType().GetProperty("LeakCyl" + i).SetValue(healthCheckEntity, cylDataList[i - 1].Leakage);
                healthCheckEntity.GetType().GetProperty("PlugGap" + i).SetValue(healthCheckEntity, cylDataList[i - 1].PlugGap);
                healthCheckEntity.GetType().GetProperty("PlugTorque" + i).SetValue(healthCheckEntity, cylDataList[i - 1].PlugFitTorque);
            }
            //return
            return healthCheckEntity;
        }
    }
}