import {type UserInfo } from '@/types/apiInterface';

export interface UserEditDialogConfig {
    visible: boolean,
    user: UserInfo | null
}

export interface UserDialogResult {
    result: boolean,
    message: string,
}

export interface UserDeleteDialogConfig {
    visible: boolean,
    Id: number
}

export interface UserUpdateDialogResult {
    result: boolean,
    message: string,
}

export interface MessageDialogConfig {
    visible: boolean,
    title: string,
    message: string,
    iconConfig: IconConfig | null,
}

export interface IconConfig {
    material: string,
    color: string,
}

