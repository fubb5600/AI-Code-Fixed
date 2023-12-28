import { type FieldWork, type SignIn, type TakeLeave, type TakeLeaveViewModel, type FieldWorkViewModel, type UserInfo, type TakeLeaveSetting, type TakeLeaveSettingViewModel, type TakeLeaveDaysRuleViewModel, type TakeLeaveDaysRule, type UserInfoViewModel, type CooperationUnit, type CooperationUnitViewModel, type AnnouncePublishViewModel, type AnnouncePublish, type EventCalendarViewModel, type EventCalendarWithPeople } from '@/types/apiInterface';
import type { EventApi,  DateSelectArg } from '@fullcalendar/core/index.js';

export interface UserEditDialogConfig {
    visible: boolean,
    add: UserInfoViewModel | null,
    edit: UserInfo | null
}

export interface UserDialogResult {
    result: boolean,
    message: string,
}

export interface UserDeleteDialogConfig {
    visible: boolean,
    Id: number
}

export interface SignInAddDialogConfig {
    visible: boolean,
    signIn: SignIn | null
}

export interface SignInDialogResult {
    result: boolean,
    message: string,
}

export interface TakeLeaveEditDialoConfig {
    visible: boolean,
    add: TakeLeaveViewModel | null,
    edit: TakeLeave | null
}

export interface TakeLeaveSettingEditDialogConfig {
    visible: boolean,
    add: TakeLeaveSettingViewModel | null,
    edit: TakeLeaveSetting | null
}

export interface TakeLeaveDaysRuleEditDialogConfig {
    visible: boolean,
    add: TakeLeaveDaysRuleViewModel | null,
    edit: TakeLeaveDaysRule | null
}

export interface AnnouncePublishEditDialogConfig {
    visible: boolean,
    add: AnnouncePublishViewModel | null,
    edit: AnnouncePublish | null
}

export interface DeleteDialogConfig {
    visible: boolean,
    Id: number
}

export interface FieldWorkEditDialoConfig {
    visible: boolean,
    addField: FieldWorkViewModel | null,
    editField: FieldWork | null
}

export interface CooperationUnitEditDialogConfig {
    visible: boolean,
    add: CooperationUnitViewModel | null,
    edit: CooperationUnit | null
}

export interface EventCalendarEditDialogConfig {
    visible: boolean,
    add: DateSelectArg | null,
    edit: EventApi | null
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

export interface CalendarConfig {
    week: {
        startsOn: 'sunday' | 'monday';
        nDays: 5 | 7;
        scrollToHour: number;
    };
    month: {
        showTrailingAndLeadingDates?: boolean;
    };
    locale?: string;
    style: {
        fontFamily: string;
    };
    defaultMode?: 'month' | 'week' | 'day';
    isSilent?: boolean;
    showCurrentTime?: boolean;
}

