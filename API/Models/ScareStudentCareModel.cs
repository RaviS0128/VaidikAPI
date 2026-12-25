using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace API.Models
{

    public class ScareStudentCareModel
    { }

    public class teacherdefaultmessage
    {
        public int mid { get; set; }
        public string message { get; set; }
    }
    public class GetLoginInfo
    {
        public string username { get; set; }
        public string password { get; set; }
        public string rolename { get; set; }
        public string islockedout { get; set; }
        public string isapproved { get; set; }
        public string lastlogindate { get; set; }
        public string lastlockoutdate { get; set; }
        public string lastpasswordchangeddate { get; set; }
    }

    public class ViewProfile
    {
        public string userid { get; set; }
        public string admissionno { get; set; }
        public string stname { get; set; }
        public string stdoad { get; set; }
        public string staddrres { get; set; }
        public string stcontact { get; set; }
        public string fathername { get; set; }
        public string fatherdesignation { get; set; }
        public string fatherphone { get; set; }
        public string fatherdob { get; set; }
        public string mothername { get; set; }
        public string motherdesignation { get; set; }
        public string motherphone { get; set; }
        public string motherdob { get; set; }
        public string contactperson { get; set; }
        public string contactmob { get; set; }
        public string contactemail { get; set; }
        public string profilepic { get; set; }
        public string bloodgroup { get; set; }
        public string relegion { get; set; }
        public string nationality { get; set; }
        public string medicalhistory { get; set; }
        public string gender { get; set; }
        public string rollno { get; set; }
        public string house { get; set; }
        public string classname { get; set; }
        public string fatherraddress { get; set; }
        public string fatherofficeaddress { get; set; }
        public string fatheremail1 { get; set; }
        public string fatheremail2 { get; set; }
        public string fathermob2 { get; set; }
        public string fatherprofession { get; set; }
        public string motherraddress { get; set; }
        public string motherofficeaddress { get; set; }
        public string motheremail1 { get; set; }
        public string motheremail2 { get; set; }
        public string mothermob2 { get; set; }
        public string motherprofession { get; set; }
        public string dob { get; set; }
        public string transport { get; set; }
        public string sibling { get; set; }
        public string dateofanniversary { get; set; }
        public string section { get; set; }
    }
    public class TeacherViewProfile
    {
        public string name { get; set; }
        public string address { get; set; }
        public string mobile { get; set; }
        public string dob { get; set; }
        public string dob1 { get; set; }
        public string firstname { get; set; }
        public string midname { get; set; }
        public string lastname { get; set; }
        public string gender { get; set; }
        public string marriedstatus { get; set; }
        public string doannerversary { get; set; }
        public string doj { get; set; }
        public string mobile2 { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string email2 { get; set; }
        public string paddress { get; set; }
        public string Fathermob { get; set; }
        public string emergencyno { get; set; }
        public string fathername { get; set; }
        public string religion { get; set; }
        public int userid { get; set; }
        public string profilepic { get; set; }
    }
    public class GetDashBoardInfo
    {
        public string name { get; set; }
        public string admissionno { get; set; }
        public string fathername { get; set; }
        public string mothername { get; set; }
        public string dateofbirth { get; set; }
        public string dateofadminssion { get; set; }
        public string contactno { get; set; }
        public string classname { get; set; }
        public string address { get; set; }
        public string profilepic { get; set; }
        public string username { get; set; }
        public int yrid { get; set; }
        public int userid { get; set; }
        public int classid { get; set; }
        public List<newsnotice> newsnotice { get; set; }
        public List<Birthday> teacherbirthday { get; set; }
        public List<Birthday> studentbirthday { get; set; }
        public List<thought> todaythought { get; set; }


    }
    public class newsnotice
    {
        public int news_id { set; get; }
        public string nheading { set; get; }
        public string nallnotice { set; get; }
        public string updatedate { set; get; }
        public string noticetype { set; get; }
        public int action { set; get; }


    }

    public class Birthday
    {
        public string name { get; set; }
        public string contactno { get; set; }
        public string birthday { get; set; }
        public string username { get; set; }
        public string profilepic { get; set; }
    }

    public class BirthdayDetail
    {
        public List<Birthday> studentbirthday { get; set; }
        public List<Birthday> teacherbirthday { get; set; }

    }

    public class activities
    {
        public int MstId { get; set; }
        public int AcadID { get; set; }
        public string Date { get; set; }
        public string Event { get; set; }
        public int DayType { get; set; }
        public string ActivityTitle { get; set; }
        public int YrId { get; set; }
        public string date1 { get; set; }
        public string day { get; set; }
        public int rowNo { get; set; }
        public string Month { get; set; }
    }

    public class circular
    {
        public int yrid { get; set; }
        public int circularid { get; set; }
        public string title { get; set; }
        public string date { get; set; }
        public string message { get; set; }

    }
    public class thought
    {
        public string thoughttxt { get; set; }
        public string entered_by { get; set; }
    }
    public class assigment
    {

        public string name { get; set; }
        public string date { get; set; }
        public string title { get; set; }
        public string subjectname { get; set; }
        public string classname { get; set; }
        public int assignId { get; set; }
        public int classid { get; set; }
        public string assignment { get; set; }
        public int yrid { get; set; }
        public string assignmentby { get; set; }
        public string assignmentfile { get; set; }
        public string filename { get; set; }
    }

    public class attandence
    {
        public int yrid { get; set; }
        public int classid { get; set; }
        public int stid { get; set; }
        public string date { get; set; }
        public string attandencetype { get; set; }
        public string date1 { get; set; }
        public string day { get; set; }
        public string month { get; set; }

    }

    public class getsyllabas
    {
        public string subjectname { get; set; }
        public string classname { get; set; }
        public int yrid { get; set; }
        public int classid { get; set; }
        public int subjectid { get; set; }
        public int syllabusid { get; set; }
        public string syllabustxt { get; set; }
    }

    public class syllabusterms
    {
        public int termid { get; set; }
        public string termname { get; set; }
    }

    public class mailbox
    {
        public string mailid { get; set; }
        public string subject { get; set; }
        public string fromname { get; set; }
        public string fromid { get; set; }
        public string toname { get; set; }
        public string toid { get; set; }
        public string createdon { get; set; }
        public string readon { get; set; }
        public string body { get; set; }
        public string isread { get; set; }
        public string date1 { get; set; }
        public string rdate1 { get; set; }

    }
    public class question
    {
        public int yrid { get; set; }
        public string name { get; set; }
        public int questionid { get; set; }
        public string questions { get; set; }
        public string askingdate { get; set; }
        public string username { get; set; }
        public string role { get; set; }
        public string profilepic { get; set; }
        public string response { get; set; }
        public List<Answers> answers { get; set; }
    }

    public class Answers
    {
        public int questionid { get; set; }
        public string answer { get; set; }
        public string name { get; set; }
        public string photo { get; set; }
        public string answerdate { get; set; }
        public string role { get; set; }
        public string respose { get; set; }
        public string username { get; set; }

    }

    public class timetable
    {
        public string classs { get; set; }
        public string subjectname { get; set; }
        public string name { get; set; }
        public string tid { get; set; }
        public string classid { get; set; }
        public string day { get; set; }
        public string peroid { get; set; }
        public string pstime { get; set; }
        public string petime { get; set; }
        public string subjectid { get; set; }
        public string photo { get; set; }
        public string teacherid { get; set; }
        public string slno { get; set; }
        public string yrid { get; set; }
    }

    public class ClassTest
    {
        public int stid { get; set; }
        public string examname { get; set; }
        public string subjectname { get; set; }
        public string examdt { get; set; }
        public string maxmarks { get; set; }
        public string passmarks { get; set; }
        public string mark { get; set; }
        public string show { get; set; }
        public string slno { get; set; }
        public string yrid { get; set; }
        public string classid { get; set; }
        public string subjectid { get; set; }
        public string examdate { get; set; }
    }

    public class BusRoute
    {

        public string busrouteno { get; set; }
        public string routedescription { get; set; }
        public string morningbustiming { get; set; }
        public string afternoonbustiming { get; set; }
        public string drivername { get; set; }
        public string driverconactno { get; set; }
        public string routeinchargename { get; set; }
        public string routeinchargemob { get; set; }
        public string busstopno { get; set; }
        public string arrivaltimemorning { get; set; }
        public string arrivaltimeafternoon { get; set; }
        public string busstopname { get; set; }

    }

    public class subjectmaster
    {
        public string subjectname { get; set; }
        public int yrid { get; set; }
        public int subjectid { get; set; }
        public int classid { get; set; }
    }

    public class classmaster
    {
        public string classname { get; set; }
        public int classid { get; set; }

    }

    public class parentstudentmastetr
    {



        public string name { get; set; }
        public string date { get; set; }
        public string title { get; set; }
        public string subjectname { get; set; }
        public string classname { get; set; }
        public int assignid { get; set; }
        public int classid { get; set; }
        public string assignment { get; set; }
        public int isnew { get; set; }
        public int yrid { get; set; }
        public int assignmentby { get; set; }
        public string assignmentfile { get; set; }

    }

    public class sendmessagememberlist
    {
        public int Slno { get; set; }
        public int classid { get; set; }
        public string classname { get; set; }
        public string section { get; set; }
        public string rollno { get; set; }
        public string name { get; set; }
        public string contactperson { get; set; }
        public string mobile { get; set; }
        public string address { get; set; }
        public string viewfor { get; set; }
        public string username { get; set; }
    }

    public class TeacherDairy
    {
        public string name { get; set; }
        public string subjectname { get; set; }
        public string classname { get; set; }
        public string comments { get; set; }
        public string topic { get; set; }
        public string date { get; set; }
        public int userid { get; set; }
        public int id { get; set; }
        public int classid { get; set; }
        public int subjectid { get; set; }
        public int yrid { get; set; }
        public string attachment { get; set; }
        public string filename { get; set; }
    }

    public class relign
    {
        public int religioncd { get; set; }
        public string religion { get; set; }
    }

    public class studentexammarks
    {
        public int studentid { set; get; }
        public string rollno { set; get; }
        public int classid { set; get; }
        public string name { set; get; }
        public string fname { set; get; }
        public string mark { set; get; }
        public string maxmarks { get; set; }
        public string passmarks { get; set; }
        public string ExamDate { get; set; }
    }

    public class attandencereport
    {
        public string classname { set; get; }
        public string rollno { set; get; }
        public string stname { set; get; }
        public string fathername { set; get; }
        public int attandence { set; get; }
        public int studentid { set; get; }
        public int stclass { set; get; }

    }
}