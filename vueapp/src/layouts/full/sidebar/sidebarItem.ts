import {
    ClockEditIcon,
    HomeIcon,
    StretchingIcon, PremiumRightsIcon, RubberStampIcon,  SettingsIcon
} from 'vue-tabler-icons';


const sidebarItem = [
    {
        title: "首頁",
        icon: HomeIcon,
        to: "/main/home",
    },
    {
        header: '考勤人員管理',
        icon: ClockEditIcon,
        subItems:
            [
                {
                    title: "系統登錄管理",
                    to: "/main/attendance/SignInManagement",
                },
                {
                    title: "請假登錄管理",
                    to: "/main/attendance/TakeLeaveManagement",
                }
            ]
    },
    {
        header: '外勤登錄管理',
        icon: StretchingIcon,
        subItems:
            [
                {
                    title: "外勤登錄管理",
                    to: "/main/field/FieldWorkManagement",
                },
            ]
    },
    {
        header: '用印申請管理',
        icon: RubberStampIcon,
        subItems: [
            {
                title: "用印申請管理",
                to: "/main/stamp/StampApplyManagement",
            }
        ],
    },
    {
        header: '費用請款管理',
        icon: PremiumRightsIcon,
        subItems:
            [
                {
                    title: "差旅費申請",
                    to: "/main/expense/TravelExpenseApply",
                },
                {
                    title: "一般請款申請",
                    to: "/main/expense/InvoiceApply",
                }
            ]
    },
    {
        header: '系統後台管理',
        icon: SettingsIcon,
        subItems:
            [
                {
                    title: "考勤設定",
                    to: "/main/AttendanceSetting",
                },
                {
                    title: "員工帳號管理",
                    to: "/main/system/UserInfo",
                },
                {
                    title: "合作單位管理",
                    to: "/main/system/CooperationUnit",
                },
                {
                    title: "公文管理",
                    to: "/main/system/Annex",
                }
            ]
    }
];

export default sidebarItem;

