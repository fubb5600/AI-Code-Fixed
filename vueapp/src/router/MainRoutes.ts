const MainRoutes = {
    path: "/",
    meta: {
        requiresAuth: true
    },
    redirect: "/main",
    component: () => import("@/layouts/full/FullLayout.vue"),
    children: [
        {
            name: "Dashboard",
            path: "/",
            component: () =>
                import("@/views/main/dashboard/Dashboard.vue"),
            meta: { title: '首頁' }
        },
        {
            name: "Home",
            path: "/main/dashboard",
            component: () =>
                import("@/views/main/dashboard/Dashboard.vue"),
            meta: { title: '首頁'}
        },
        {
            name: "CompanyOrganizationView",
            path: "/main/CompanyOrganization",
            component: () =>
                import("@/views/main/basic/CompanyOrganizationView.vue"),
            meta: { title: '組織架構', main: '基本資料管理' }
        },
        {
            name: "UserInfoView",
            path: "/main/UserInfo",
            component: () =>
                import("@/views/main/basic/UserInfoView.vue"),
            meta: { title: '員工帳號', main: '基本資料管理' },
        },
        {
            name: "SignInView",
            path: "/main/SignIn",
            component: () =>
                import("@/views/main/attendance/SignInView.vue"),
            meta: { title: '打卡紀錄', main: '考勤資料管理' },
        },
        {
            name: "TakeLeaveView",
            path: "/main/TakeLeave",
            component: () =>
                import("@/views/main/attendance/TakeLeaveView.vue"),
            meta: { title: '請假紀錄', main: '考勤資料管理' },
        },
        {
            name: "AnnualLeaveView",
            path: "/main/AnnualLeave",
            component: () =>
                import("@/views/main/attendance/AnnualLeaveView.vue"),
            meta: { title: '特休查詢', main: '考勤資料管理' },
        },
        {
            name: "FieldWorkView",
            path: "/main/FieldWork",
            component: () =>
                import("@/views/main/field/FieldWorkView.vue"),
            meta: { title: '外勤紀錄', main: '外勤登錄管理' },
        },
        {
            name: "StampApplyView",
            path: "/main/StampApply",
            component: () =>
                import("@/views/main/stamp/StampApplyView.vue"),
            meta: { title: '用印申請', main:'用印申請管理' },
        },
        {
            name: "FeeApplyView",
            path: "/main/FeeApply",
            component: () =>
                import("@/views/main/fee/feeApply/FeeApplyView.vue"),
            meta: { title: '費用申請管理', main: '費用申請管理' },
        },
        {
            name: "FeeApplyApprovalView",
            path: "/main/FeeApplyApproval",
            component: () =>
                import("@/views/main/fee/feeApplyApproval/FeeApplyApprovalView.vue"),
            meta: { title: '費用審核管理', main: '費用申請管理' },
        },
        {
            name: "AttendanceSettingView",
            path: "/main/AttendanceSetting",
            component: () =>
                import("@/views/main/system/AttendanceSettingView.vue"),
            meta: { title: '考勤設定', main: '系統後台管理' },
        },
        {
            name: "PermissionSettingView",
            path: "/main/PermissionSetting",
            component: () =>
                import("@/views/main/system/PermissionSettingView.vue"),
            meta: { title: '權限設定', main: '系統後台管理' },
        },
        {
            name: "EventCalendarView",
            path: "/main/EventCalendar",
            component: () =>
                import("@/views/main/system/EventCalendarView.vue"),
            meta: { title: '行事曆設定', main: '系統後台管理' },
        },
        {
            name: "CooperationUnitView",
            path: "/main/CooperationUnit",
            component: () =>
                import("@/views/main/system/CooperationUnitView.vue"),
            meta: { title: '合作單位維護', main: '系統後台管理' },
        },
        {
            name: "AnnouncePublishView",
            path: "/main/AnnouncePublish",
            component: () =>
                import("@/views/main/system/AnnouncePublishView.vue"),
            meta: { title: '公文發布維護', main: '系統後台管理' },
        }

    ]
};

export default MainRoutes;