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
                import("@/views/main/home/Dashboard.vue"),
        },
        {
            name: "Home",
            path: "/main/home",
            component: () =>
                import("@/views/main/home/Dashboard.vue"),
        },
        {
            name: "SignInView",
            path: "/main/attendance/SignInManagement",
            component: () =>
                import("@/views/main/attendance/SignInView.vue"),
        },
        {
            name: "TakeLeaveView",
            path: "/main/attendance/TakeLeaveManagement",
            component: () =>
                import("@/views/main/attendance/TakeLeaveView.vue"),
        },
        {
            name: "FieldWorkView",
            path: "/main/field/FieldWorkManagement",
            component: () =>
                import("@/views/main/field/FieldWorkView.vue"),
        },
        {
            name: "StampApplyView",
            path: "/main/stamp/StampApplyManagement",
            component: () =>
                import("@/views/main/stamp/StampApplyView.vue"),
        },
        {
            name: "TravelExpenseView",
            path: "/main/expense/TravelExpenseApply",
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
            name: "UserInfoView",
            path: "/main/system/UserInfo",
            component: () =>
                import("@/views/main/system/UserInfoView.vue"),
        },
        {
            name: "CooperationUnitView",
            path: "/main/CooperationUnit",
            component: () =>
                import("@/views/main/system/CooperationUnitView.vue"),
        },
        {
            name: "AnnexView",
            path: "/main/Annex",
            component: () =>
                import("@/views/main/system/AnnexView.vue"),
        },
    ]
};

export default MainRoutes;