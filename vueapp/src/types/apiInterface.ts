export interface UserInfoViewModel {
    Id: number,
    UserName: string,
    EnglishName: string,
    Account: string,
    Password: string,
    OnBoardDate: string,
    Status: boolean,
    GroupId: number,
    CompanyId: number
}

export interface UserInfoQueryViewModel {
    Id: number,
    UserName: string
}

export interface SignInQueryViewModel {
    DateS: string,
    DateE: string,
    UserInfoId: number,
    TimePeriod: string,
    isLateDay: boolean,
    KeyWords: string
}

export interface SignInViewModel {
    Id: number,
    SignInDate: string,
    UserInfoId: number,
    TimeStart?: string,
    TimeEnd?: string,
    Memo?: string
}

export interface LoginViewModel {
    Account: string,
    Password: string
}


export interface TakeLeaveQueryViewModel {
    DateS: string,
    DateE: string,
    UserInfoId: number,
    TimePeriod: string,
    TakeLeaveTypeId: number,
    KeyWords: string
}

export interface TakeLeaveViewModel {
    Id: number,
    TakeLeaveDateS: string,
    TSimeS: string,
    TSimeE: string,
    TakeLeaveDateE: string,
    TEimeS: string,
    TEimeE: string,
    LunchS: string,
    LunchE: string,
    WorkS: string,
    WorkE: string,
    Memo: string,
    TakeLeaveTypeId: number,
    FileName: string,
    UploadDate: string,
    Path: string,
}

export interface FieldWorkViewModel {
    Id: number,
    FieldWorkDate: string,
    TimeS: string,
    TimeE: string,
    Memo: string,
    FieldLocationId: number,
}

export interface FieldWorkQueryViewModel {
    DateS: string,
    DateE: string,
    UserInfoId: number,
    TimePeriod: string,
    KeyWords: string
}

export interface FieldWorkStatisticsViewModel {
    UserInfoId: number,
    EnglishName: string,
    OnBoardDate: string,
    FieldTime: string,
    FieldTimes: number
}

export interface TakeLeaveSettingViewModel {
    Id: number,
    Year: number,
    CalculateSign: string | null,
    TakeLeaveHourSet: string | null,
    RestDateS: string,
    RestDateE: string,
    Memo: string | null,
    UserInfoId: number,
    AnnualLeaveRuleId: number | null,
    LeaveSetterId: number,
    TakeLeaveDaysRuleId: number
}

export interface TakeLeaveDaysRuleViewModel {
    Id: number,
    Days: number,
    Hours: number,
    Description: string,
    SalaryStandard: string,
    AdvanceLeave: string,
    Memo: string,
    TakeLeaveTypeId: number
}

export interface FieldLocationQueryViewModel {
    DateS: string,
    DateE: string,
    KeyWords: string,
    UseCount: number
}

export interface FieldLocationViewModel {
    Id: number,
    Location: string,
    Status: string,
    Memo: string
}

export interface ProjectManagementQueryViewModel {
    DateS: string,
    DateE: string,
    KeyWords: string,
    UseCount: number
}

export interface ProjectManagementViewModel {
    Id: number,
    ProjectName: string,
    Memo: string,
    UserInfoId: number
}

export interface FormFilesDTO {
    Files: File[] | null;
}


export interface AnnouncePublishViewModel {
    Id: number,
    ExpirDate: string,
    Subject: string,
    PublishContent: string,
    AnnounceDate: string
}

export interface FileViewModel {
    Id: number,
    FormFilesDTO: FormFilesDTO
}

export interface EventCalendarViewModel {
    Id: number,
    EventName: string,
    Description: string,
    Location: string,
    AllDay: boolean,
    StartDate: string,
    StartTime: string,
    EndDate: string,
    EndTime: string,
    Color: string,
    UserInfoId: number[]
}

export interface EventCalendarWithPeopleViewModel {
    UserInfoId: number[]
}

export interface EventViewModel {
    id: number,
    title: string,
    start: null,
    end: null
    startStr: string,
    endStr: string,
    allDay: boolean,
    backgroundColor: string,
    extendedProps: ExtendedPropsViewModel
}

export interface ExtendedPropsViewModel {
    startTime: string,
    endTime: string,
    content: string,
    location: string,
    color: string,
    user: EventCalendarWithPeople[]
}

export interface StampApplyViewModel {
    Id: number,
    StampDate: string,
    Description: string,
    IssueNumber: string,
    ApprovalStatus: null,
    ApprovalContent: string,
    ApprovalDate: string,
    DocumentCategoryOther: string,
    UserInfoId: number,
    StampTypeId: number,
    DocumentTypeId: number,
    FieldLocationId: number,
    ApprovalPersonId: number
}

export interface StampTypeViewModel {
    Id: number,
    TypeName: string,
    Memo: string,
    UserInfoId: number
}

export interface DocumentTypeViewModel {
    Id: number,
    TypeName: string,
    Memo: string,
    UserInfoId: number
}

export interface DeleteViewModel {
    Id: number[]
}

export interface EventCalendarQueryViewModel {
    StartTime: string,
    EndTime: string,
}

export interface LoginTodayModel {
    Id: number,
    EnglishName: string,
    OnBoardDate: string,
    SignInDate: string,
    SignInStatusTypeId: number
}
export interface StampApplyQueryViewModel {
    DateS: string,
    DateE: string,
    UserInfoId: number,
    StampTypeId: number,
    KeyWords: string
}

export interface FeeApplyViewModel {
    Id: number,
    ProductName: string,
    Type: string,
    Unit: string,
    Count: number,
    Price: number,
    ReceiptNumber: string,
    InvoiceNumber: string,
    InvoiceDate: string,
    Memo: string,
    UserInfoId: number,
    PaymentTypeId: number,
    FeeApplyApprovalId: number
}

export interface FeeApplyApprovalViewModel {
    Id: number,
    FeeApplyName: string,
    Total: number,
    ApprovalStatus: boolean,
    ApprovalDate: string,
    ApprovalContent: string,
    PaymentStatus: boolean,
    PaymentDate: string,
    ProjectManagementId: number,
    InvoiceId: number[]
}

export interface FeeApplyApprovalQueryViewModel {
    Id: number,
    ApprovalStatus: boolean,
    ApprovalContent: string,
    PaymentStatus: boolean
}

export interface FeeApplyApprovalQueryViewModel {
    DateS: null,
    DateE: null,
    ApprovalStatus: null,
    PaymentStatus: null,
    User: number
}


export interface FeeApplyQueryViewModel {
    DateS: string,
    DateE: string,
    PaymentTypeId: number
}

export interface CompanyBenefitsQueryViewModel {
    DateS: string,
    DateE: string,
    IEDate: string
}

export interface CompanyBenefitsViewModel {
    Id: number,
    Type: string,
    IEDate: string,
    ReceiptNumber: string,
    ProductName: string,
    ProductType: string,
    Price: number
    Memo: string,
    UserInfoId: number
}

export interface CompanyBenefitsStatisticsViewModel {
    MonthYear: string,
    Income: number,
    Expense: number,
    Balance: number,
    CompanyBenefits: CompanyBenefits[]
}

export interface GroupViewModel {
    UserInfoId: string,
    GroupId: number,

}

export interface PersonalInfoViewModel {
    Id: number,
    Gender: string,
    BloodType: string,
    Birth: string,
    MaritalStatus: string,
    IDNo: string,
    MobilePhone: string,
    ResidenceAddr: string,
    Address: string,
    EmergencyContact: string,
    Relationships: string,
    HomePhone: string,
    CellPhone: string,
    CollegeGraduated: string,
    Department: string,
    Degree: string,
    GraduationOrNot: string,
    EnrollmentDate: string,
    WithdrawalDate: string,
    Memo: string,
    FileName: string,
    UploadDate: string,
    Path: string,
    UserInfoId: number

}

export interface PersonalInfoQueryViewModel {
    Role: number,
    KeyWords: string
}

export interface PersonalInfoFileViewModel {
    Id: number,
    FileName: string,
    UploadDate: string,
    Path: string
}

export interface PersonalInfoBackgroundViewModel {
    PersonalInfoId: number,
    WorkExperience: WorkExperienceViewModel[],
    FamilyBackground: FamilyBackgroundViewModel[],
    AchievementExperience: AchievementExperienceViewModel[],
    SkillRecord: SkillRecordViewModel[],
    Certificate: CertificateViewModel[]
}

export interface WorkExperienceViewModel {
    Id: number,
    ServiceUnit: string,
    Position: string,
    StartDate: string,
    EndDate: string,
    ReasonForLeaving: string,
    ServiceUnitError: string,
    PositionError: string,
    ReasonForLeavingError: string
}

export interface FamilyBackgroundViewModel {
    Id: number,
    RelativeTitle: string,
    Name: string,
    Job: string,
    RelativeTitleError: string,
    NameError: string,
    JobError: string
}


export interface AchievementExperienceViewModel {
    Id: number,
    ServiceObject: string,
    ProjectName: string,
    Role: string,
    ProjectDate: string,
    ServiceObjectError: string,
    ProjectNameError: string,
    RoleError: string,
}

export interface SkillRecordViewModel {
    Id: number,
    TechnicalSkill: string,
    TechnicalSkillError: string
}


export interface CertificateViewModel {
    Id: number,
    CertificateName: string,
    FileName: string,
    UploadDate: string,
    Path: string,
    FormFilesDTO: FormFilesDTO,
    CertificateNameError: string
}

export interface AuthorityViewModel {
    GroupId: number,
    AuthList: number[]
}

export interface AuthorityQueryViewModel {
    GroupId: number
}

export interface AuthViewModel {
    UserInfoId: number,
    GroupId: number,
    AuthList: []
}

export interface AnnualLeaveViewModel {
    Id: number,
    EnglishName: string,
    Seniority: string,
    SettlementDateS: string,
    SettlementDateE: string,
    AnnualLeaveDays: number,
    UsedHours: string,
    UnUseHours: string,
    UserInfoId: number,
    AnnualLeaveRuleId: number,
    Settlements: SettlementViewModel[]
}

export interface SettlementViewModel {
    Id: number,
    SettlementAmount: number,
    SettlementHour: number,
    Memo: string,
    UserInfoId: number,
    Price: number | null
}

export interface AnnualLeaveDaysViewModel {
    Id: number,
    SettlementDateS: string,
    SettlementDateE: string,
    AnnualLeaveDays: number,
    Memo: string,
    Status: boolean
    UserInfoId: number
}

// Model
export interface UserInfo {
    Id: number,
    UserName: string,
    EnglishName: string,
    Account: string,
    Password: string,
    OnBoardDate: string,
    Status: boolean,
    EditDate: string,
    GroupId: number
}

export interface SignIn {
    Id: number,
    SignInDate: string,
    UserInfoId: number
}
export interface TakeLeave {
    Id: number,
    TakeLeaveDateS: string,
    TakeLeaveDateE: string,
    TotalHours: string,
    Memo: string,
    ApprovalStatus: boolean,
    ApprovalDate: string,
    ApprovalContent: string,
    CreateDate: string,
    FileName: string,
    UploadDate: string,
    Path: string,
    UserInfoId: number,
    TakeLeaveTypeId: number,
    ApprovalPersonId: number,
    Remark: string
}

export interface TakeLeaveResponse {
    Data: TakeLeave[];
    Remark: string;
}

export interface TakeLeaveType {
    Id: number,
    TypeName: string,
}

export interface FieldLocation {
    Id: number,
    Location: string,
    Status: string,
    Memo: string,
    UserInfoId: number
}

export interface FieldWork {
    Id: number,
    FieldWorkDateS: string,
    FieldWorkDateE: string,
    Memo: string,
    EditDate: string,
    UserInfoId: number,
    FieldLocationId: number,
}

export interface AnnualLeave {
    Id: number,
    AnnualLeaveYears: number,
    Seniority: string,
    SettlementDateS: string,
    SettlementDateE: string,
    AnnualLeaveDays: string,
    AnnualLeaveHours: string,
    UsedHours: string,
    UnUsedHours: string,
    Settlement: string,
    ApprovalStatus: null,
    ApprovalDate: string,
    ApprovalContent: string,
    UserInfoId: number,
    ApprovalPersonId: number,
    AnnualLeaveRuleId: number
}

export interface AnnualLeaveRule {
    Id: number,
    Name: string,
    Description: string,
    AnnualLeaveDays: number,
    AnnualLeaveHours: number
}

export interface TakeLeaveDaysRule {
    Id: number,
    Days: number,
    Hours: number,
    Description: string,
    SalaryStandard: string,
    AdvanceLeave: string,
    EditDate: string,
    Memo: string,
    TakeLeaveTypeId: number,
    TakeLeaveType: TakeLeaveType
}

export interface AnnouncePublish {
    Id: number,
    AnnounceDate: string,
    ExpirDate: string,
    Subject: string,
    PublishContent: string,
    AnnouncePublishFile: AnnouncePublishFile[]
}

export interface AnnouncePublishFile {
    Id: number,
    FileName: string,
    UploadDate: string,
    Path: string,
    AnnouncePublishId: number
}

export interface EventCalendar {
    Id: number,
    EventName: string,
    Description: string,
    Location: string,
    AllDay: boolean,
    StartDate: string,
    EndDate: string,
    Color: string,
    Memo: string,
    CreateDate: string,
    EventCalendarWithPeople: EventCalendarWithPeople[] | null
}

export interface EventCalendarWithPeople {
    Id: number,
    UserInfoId: number
}

export interface StampApply {
    Id: number,
    StampDate: string,
    Description: string,
    IssueNumber: string,
    ApprovalStatus: null,
    ApprovalContent: string,
    ApprovalDate: string,
    DocumentCategoryOther: string,
    UserInfoId: number,
    StampTypeId: number,
    DocumentTypeId: number,
    FieldLocationId: number,
    ApprovalPersonId: number,
    FieldLocation: FieldLocation,
    StampApplyFile: StampApplyFile[]
}

export interface StampApplyFile {
    Id: number,
    FileName: string,
    UploadDate: string,
    Path: string,
    StampApplyId: number
}

export interface StampType {
    Id: number,
    TypeName: string,
    Memo: string,
    UserInfoId: number,
    StampTypeFile: StampTypeFile[]
}

export interface StampTypeFile {
    Id: number,
    FileName: string,
    UploadDate: string,
    Path: string,
    StampTypeId: number
}

export interface DocumentType {
    Id: number,
    TypeName: string,
    Memo: string,
    UserInfoId: number
}

export interface FeeApply {
    Id: number,
    ProductName: string,
    Type: string,
    Unit: string,
    Count: number,
    Price: number,
    ReceiptNumber: string,
    InvoiceNumber: string,
    InvoiceDate: string,
    Memo: string,
    CreateDate: string,
    UserInfoId: number,
    PaymentTypeId: number,
    FeeApplyApprovalId: number,
    FeeApplyApproval: [],
}

export interface FeeApplyApproval {
    Id: number,
    FeeApplyName: string,
    Total: number,
    ApprovalStatus: boolean,
    ApprovalDate: string,
    ApprovalContent: string,
    PaymentStatus: boolean,
    PaymentDate: string,
    CreateDate: string,
    ApprovalPersonId: number,
    ProjectManagementmentId: number,
    FeeApply: []
}

export interface PaymentType {
    Id: number,
    TypeName: string
}

export interface ProjectManagement {
    Id: number,
    ProjectName: string,
    Memo: string,
    UserInfoId: number
}

export interface CompanyBenefits {
    Id: number,
    Type: string,
    IEDate: string,
    ReceiptNumber: string,
    ProductName: string,
    ProductType: string,
    Price: number
    Memo: string,
    UserInfoId: number
}

export interface Authority {
    Id: number,
    GroupId: number,
    PageFunctionID: number
}

export interface Group {
    Id: number,
    GroupName: string,
    Authority: Authority[] | null
}

export interface PersonalInfo {
    Id: number,
    Gender: string,
    BloodType: string,
    Birth: string,
    MaritalStatus: string,
    IDNo: string,
    MobilePhone: string,
    ResidenceAddr: string,
    Address: string,
    EmergencyContact: string,
    Relationships: string,
    HomePhone: string,
    CellPhone: string,
    CollegeGraduated: string,
    Department: string,
    Degree: string,
    GraduationOrNot: string,
    EnrollmentDate: string,
    WithdrawalDate: string,
    Memo: string,
    FileName: string,
    UploadDate: string,
    Path: string,
    EditDate: string,
    UserInfoId: number,
    WorkExperience: WorkExperience[],
    FamilyBackground: FamilyBackground[],
    AchievementExperience: AchievementExperience[],
    SkillRecord: SkillRecord[],
    Certificate: Certificate[]
}

export interface WorkExperience {
    Id: number,
    ServiceUnit: string,
    Position: string,
    StartDate: string,
    EndDate: string,
    ReasonForLeaving: string,
    PersonalInfoId: number
}

export interface FamilyBackground {
    Id: number,
    RelativeTitle: string,
    Name: string,
    Job: string,
    PersonalInfoId: number
}

export interface AchievementExperience {
    Id: number,
    ServiceObject: string,
    ProjectName: string,
    Role: string,
    ProjectDate: string,
    PersonalInfoId: number
}

export interface SkillRecord {
    Id: number,
    TechnicalSkill: string,
    PersonalInfoId: number
}

export interface Certificate {
    Id: number,
    CertificateName: string,
    FileName: string,
    UploadDate: string,
    Path: string,
    PersonalInfoId: number
}

export interface Settlement {
    Id: number,
    SettlementAmount: number,
    SettlementHour: number,
    Memo: string,
    UserInfoId: number
}

export interface SignInStatisticsViewModel {
    UserInfoId: number,
    EnglishName: string,
    OnBoardDate: string,
    SignInDate: string,
    SignInStatusTypeId: number
}
export interface TakeLeaveSpecialAdd {
    Id: number,
    Year: number,
    AnnualLeaveDays: number,
    EditDate: string,
    UserInfoId: number,
    ApprovalPersonId: number
}
