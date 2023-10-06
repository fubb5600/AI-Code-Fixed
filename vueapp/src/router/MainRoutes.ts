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
            path: "/main/SignInReport",
            component: () =>
                import("@/views/main/attendance/SignInView.vue"),
        },
        {
            name: "TakeLeaveView",
            path: "/main/TakeLeaveReport",
            component: () =>
                import("@/views/main/attendance/TakeLeaveView.vue"),
        },
        {
            name: "FieldWorkView",
            path: "/main/FieldWorkReport",
            component: () =>
                import("@/views/main/field/FieldWorkView.vue"),
        },
        {
            name: "StampApplyView",
            path: "/main/StampApplyReport",
            component: () =>
                import("@/views/main/stamp/StampApplyView.vue"),
        },
        {
            name: "TravelExpenseView",
            path: "/main/TravelExpenseReport",
            component: () =>
                import("@/views/main/expense/TravelExpenseView.vue"),
        },
        {
            name: "InvoiceView",
            path: "/main/InvoiceReport",
            component: () =>
                import("@/views/main/expense/InvoiceView.vue"),
        },
        {
            name: "UserAccountView",
            path: "/main/UserAccount",
            component: () =>
                import("@/views/main/system/UserAccountView.vue"),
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