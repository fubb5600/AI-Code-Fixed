export interface UserInfoViewModel {
    Id: number,
    UserName: string,
    EnglishName: string,
    IDNo: string,
    Tel: string,
    Account: string,
    Password: string,
    Permissions: string,
    OnBoardDate: string,
    Status: boolean
}

export interface SignInQueryViewModel {
    DateS: string,
    DateE: string,
    UserInfoId: number,
    TimePeriod: string,
    isLateDay: boolean
}

export interface SignInViewModel {
    Id: number,
    SignInDate: string,
    UserInfoId: number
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
}

export interface TakeLeaveViewModel {
    Id: number,
    TakeLeaveDateS: string,
    TSimeS: string,
    TSimeE:string,
    TakeLeaveDateE: string,
    TEimeS: string,
    TEimeE:string,
    Memo: string,  
    TakeLeaveTypeId: number,
}
// Model
export interface UserInfo {
    Id: number,
    UserName: string,
    EnglishName: string,
    IDNo: string,
    Tel: string,
    Account: string,
    Password: string,
    Permissions: string,
    OnBoardDate: string,
    Status: boolean,
    EditDate: string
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
    SignStatus: boolean,
    Memo: string,
    CreateDate:string,
    UserInfoId: number,
    TakeLeaveTypeId: number,
    SignOfUserInfoId: number
}

export interface TakeLeaveType {
    Id: number,
    TypeName: string,
}