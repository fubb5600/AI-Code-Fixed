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
    UserInfoId: number,
    SignInDateS: string,
    SignInDateE: string,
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