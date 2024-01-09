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
            meta: { title: '組織架構' }
        },
        {
            name: "UserInfoView",
            path: "/main/UserInfo",
            component: () =>
                import("@/views/main/basic/UserInfoView.vue"),
            meta: { title: '員工帳號' },
        },
        {
            name: "SignInView",
            path: "/main/SignIn",
            component: () =>
                import("@/views/main/attendance/SignInView.vue"),
            meta: { title: '打卡紀錄' },
        },
        {
            name: "TakeLeaveView",
            path: "/main/TakeLeave",
            component: () =>
                import("@/views/main/attendance/TakeLeaveView.vue"),
        },
        {
            name: "AnnualLeaveView",
            path: "/main/AnnualLeave",
            component: () =>
                import("@/views/main/attendance/AnnualLeaveView.vue"),
        },
        {
            name: "FieldWorkView",
            path: "/main/FieldWork",
            component: () =>
                import("@/views/main/field/FieldWorkView.vue"),
        },
        {
            name: "StampApplyView",
            path: "/main/StampApply",
            component: () =>
                import("@/views/main/stamp/StampApplyView.vue"),
        },
        {
            name: "TravelExpenseView",
            path: "/main/TravelExpenseApply",
            component: () =>
                import("@/views/main/expense/TravelExpenseView.vue"),
        },
        {
            name: "InvoiceView",
            path: "/main/expense/InvoiceApply",
            component: () =>
                import("@/views/main/expense/InvoiceView.vue"),
        },
        {
            name: "AttendanceSettingView",
            path: "/main/AttendanceSetting",
            component: () =>
                import("@/views/main/system/AttendanceSettingView.vue"),
        },
        {
            name: "PermissionSettingView",
            path: "/main/PermissionSetting",
            component: () =>
                import("@/views/main/system/PermissionSettingView.vue"),
        },
        {
            name: "EventCalendarView",
            path: "/main/EventCalendar",
            component: () =>
                import("@/views/main/system/EventCalendarView.vue"),
        },
        {
            name: "CooperationUnitView",
            path: "/main/CooperationUnit",
            component: () =>
                import("@/views/main/system/CooperationUnitView.vue"),
        },
        {
            name: "AnnouncePublishView",
            path: "/main/AnnouncePublish",
            component: () =>
                import("@/views/main/system/AnnouncePublishView.vue"),
        }

    ]
};

export default MainRoutes;