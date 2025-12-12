import {
    type FieldWork, type SignIn, type TakeLeave, type TakeLeaveViewModel, type FieldWorkViewModel, type UserInfo,
    type TakeLeaveSettingViewModel, type TakeLeaveDaysRuleViewModel, type TakeLeaveDaysRule,
    type UserInfoViewModel, type FieldLocation, type FieldLocationViewModel, type AnnouncePublishViewModel,
    type AnnouncePublish, type StampApplyViewModel, type StampApply, type StampType, type FeeApplyViewModel, type FeeApply,
    type FeeApplyApproval, type FeeApplyApprovalQueryViewModel, type ProjectManagementViewModel, type ProjectManagement,
    type StampTypeViewModel, type DocumentType, type DocumentTypeViewModel,
    type CompanyBenefits, type CompanyBenefitsViewModel, type CompanyBenefitsStatisticsViewModel,
    type PersonalInfo, type PersonalInfoViewModel, type Authority, type Group,
     type AnnualLeaveViewModel, type AnnualLeaveDaysViewModel
} from '@/types/apiInterface';

import type { EventApi, DateSelectArg } from '@fullcalendar/core/index.js';

export interface UserEditDialogConfig {
    visible: boolean,
    add: UserInfoViewModel | null,
    edit: UserInfo | null
}

export interface UserDialogResult {
    result: boolean,
    message: string,
}

export interface UserInfoFormConfig {
    add: UserInfo | null,
    edit: UserInfoViewModel | null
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

export interface TakeLeaveEditDialogConfig {
    visible: boolean,
    add: TakeLeaveViewModel | null,
    edit: TakeLeave | null
}

export interface TakeLeaveSettingEditDialogConfig {
    visible: boolean,
    add: TakeLeaveSettingViewModel | null,
    edit: TakeLeaveSettingViewModel | null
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

export interface GroupEditDialogConfig {
    visible: boolean,
    add: Group | null,
    edit: Group | null
}

export interface SalaryEditDialogConfig {
    visible: boolean,
    add: AnnualLeaveViewModel | null
}

export interface DeleteDialogConfig {
    visible: boolean,
    Id: number[]
}

export interface FieldWorkEditDialogConfig {
    visible: boolean,
    add: FieldWorkViewModel | null,
    edit: FieldWork | null
}

export interface FieldLocationEditDialogConfig {
    visible: boolean,
    add: FieldLocationViewModel | null,
    edit: FieldLocation | null
}

export interface ProjectManagementEditDialogConfig {
    visible: boolean,
    add: ProjectManagementViewModel | null,
    edit: ProjectManagement | null
}

export interface EventCalendarEditDialogConfig {
    visible: boolean,
    add: DateSelectArg | null,
    edit: EventApi | null
}

export interface EventCalendarDetailDialogConfig {
    visible: boolean,
    detail: EventApi | null
}

export interface AnnouncePublishDetailDialogConfig {
    visible: boolean,
    detail: AnnouncePublish | null
}

export interface StampApplyEditDialogConfig {
    visible: boolean,
    add: StampApplyViewModel | null,
    edit: StampApply | null
}

export interface StampApplyDetailDialogConfig {
    visible: boolean,
    detail: StampApply | null
}

export interface FeeApplyEditDialogConfig {
    visible: boolean,
    edit: FeeApply[] | null,
    title: string,
    feeApplyName: string
}

export interface FeeApplyDetailDialogConfig {
    visible: boolean,
    detail: FeeApply[] | null,
    title: string,
    feeApplyName: string
}

export interface FeeApplyAddDialogConfig {
    visible: boolean,
    add: FeeApplyViewModel | null
}

export interface FeeApplyFormDialogConfig {
    visible: boolean,
    add: FeeApplyViewModel | null,
    edit: FeeApply | null,
}

export interface FeeApplyApprovalEditDialogConfig {
    visible: boolean,
    edit: FeeApplyApproval | null
}

export interface PaymentEditDialogConfig {
    visible: boolean,
    edit: FeeApplyApproval | null
}

export interface ApprovalDialogConfig {
    visible: boolean,
    id: number,
    title: string,
    content: string,
    kind: string,
    func: string
}

export interface StampApprovalDialogConfig {
    visible: boolean,
    edit: StampApply | null
}

export interface StampTypeEditDialogConfig {
    visible: boolean,
    add: StampTypeViewModel | null,
    edit: StampType | null
}

export interface DocumentTypeEditDialogConfig {
    visible: boolean,
    add: DocumentTypeViewModel | null,
    edit: DocumentType | null
}

export interface FeeApplyEditFormDialogConfig {
    visible: boolean,
    edit: FeeApply | null
}

export interface CompanyBenefitsEditDialogConfig {
    visible: boolean,
    add: CompanyBenefitsViewModel | null,
    edit: CompanyBenefitsStatisticsViewModel | null,
}

export interface CompanyBenefitsDetailDialogConfig {
    visible: boolean,
    detail: CompanyBenefitsStatisticsViewModel | null,
}

export interface CompanyBenefitsFormDialogConfig {
    visible: boolean,
    add: CompanyBenefitsViewModel | null,
    edit: CompanyBenefits | null,
}

export interface SearchApprovalConfig {
    search: FeeApplyApprovalQueryViewModel | null,
}

export interface PersonalInfoEditDialogConfig {
    visible: boolean,
    add: PersonalInfoViewModel | null,
    edit: PersonalInfo | null,
}

export interface PersonalInfoFormConfig {
    add: PersonalInfoViewModel | null,
    edit: PersonalInfo | null,
}

export interface AnnualLeaveEditDialogConfig {
    visible: boolean,
    add: AnnualLeaveDaysViewModel | null,
    annual: any,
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
