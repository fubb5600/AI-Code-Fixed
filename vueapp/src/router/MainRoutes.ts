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
            meta: { title: '首頁' }
        },
        {
            name: "UserAccountView",
            path: "/main/UserAccount",
            component: () =>
                import("@/views/main/basic/UserAccountView.vue"),
            meta: { title: '個人帳號管理', main: '基本資料管理' },
        },
        {
            name: "PersonalInfoView",
            path: "/main/PersonalInfo",
            component: () =>
                import("@/views/main/basic/PersonalInfoView.vue"),
            meta: { title: '個人資料管理', main: '基本資料管理' },
        },
        {
            name: "TakeLeaveView",
            path: "/main/TakeLeave",
            component: () =>
                import("@/views/main/attendance/TakeLeaveView.vue"),
            meta: { title: '請休管理', main: '考勤資料管理' },
        },
        {
            name: "AnnualLeaveView",
            path: "/main/AnnualLeave",
            component: () =>
                import("@/views/main/attendance/AnnualLeaveView.vue"),
            meta: { title: '特休管理', main: '考勤資料管理' },
        },
        {
            name: "FieldWorkView",
            path: "/main/FieldWork",
            component: () =>
                import("@/views/main/field/FieldWorkView.vue"),
            meta: { title: '外勤管理', main: '考勤資料管理' },
        },
        {
            name: "StampApplyView",
            path: "/main/StampApply",
            component: () =>
                import("@/views/main/stamp/StampApplyView.vue"),
            meta: { main: '用印申請管理' },
        },
        {
            name: "FeeApplyView",
            path: "/main/FeeApply",
            component: () =>
                import("@/views/main/fee/FeeApplyView.vue"),
            meta: { title: '費用申請管理', main: '費用申請管理' },
        },
        {
            name: "CompanyBenefitsView",
            path: "/main/CompanyBenefits",
            component: () =>
                import("@/views/main/company/CompanyBenefitsView.vue"),
            meta: { title: '福利金', main: '公司福利' },
        },
        {
            name: "CompanyVoteView",
            path: "/main/CompanyVote",
            component: () =>
                import("@/views/main/company/CompanyVoteView.vue"),
            meta: { title: '投票', main: '公司福利' },
        },
        {
            name: "EventCalendarView",
            path: "/main/EventCalendar",
            component: () =>
                import("@/views/main/system/EventCalendarView.vue"),
            meta: { title: '行事曆設定', main: '系統後台管理' },
        },
        {
            name: "FieldLocationView",
            path: "/main/FieldLocation",
            component: () =>
                import("@/views/main/system/FieldLocationView.vue"),
            meta: { title: '外勤地點管理', main: '系統後台管理' },
        },
        {
            name: "ProjectManagementView",
            path: "/main/ProjectManagement",
            component: () =>
                import("@/views/main/system/ProjectManagementView.vue"),
            meta: { title: '專案名稱管理', main: '系統後台管理' },
        },
        
        {
            name: "StampManageView",
            path: "/main/StampManage",
            component: () =>
                import("@/views/main/system/StampManageView.vue"),
            meta: { title: '用印管理', main: '系統後台管理' },
        },
        {
            name: "AnnouncePublishView",
            path: "/main/AnnouncePublish",
            component: () =>
                import("@/views/main/system/AnnouncePublishView.vue"),
            meta: { title: '公告管理', main: '系統後台管理' },
        },
        {
            name: "SystemAccountView",
            path: "/main/SystemAccount",
            component: () =>
                import("@/views/main/system/SystemAccountView.vue"),
            meta: { title: '帳號管理', main: '系統後台管理' },
        },
        {
            name: "AuthorityView",
            path: "/main/Authority",
            component: () =>
                import("@/views/main/system/AuthorityView.vue"),
            meta: { title: '權限設定', main: '系統後台管理' },
        },
        {
            name: "LoginManagementView",
            path: "/main/LoginManagement",
            component: () => import("@/views/main/system/LoginManagementView.vue"),
            meta: { title: '登入管理', main: '系統後台管理' },
        },
    ]
};

export default MainRoutes;
