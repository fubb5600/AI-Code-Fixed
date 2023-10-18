import {
    ClockEditIcon,
    HomeIcon,
    StretchingIcon, PremiumRightsIcon, RubberStampIcon, FileAnalyticsIcon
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
                    to: "/main/SignInReport",
                },
                {
                    title: "請假登錄管理",
                    to: "/main/TakeLeaveReport",
                }
            ]
    },
    {
        header: '外勤登錄管理',
        icon: StretchingIcon,
        subItems:
            [
                {
                    title: "外勤登記簿",
                    to: "/main/FieldWorkReport",
                },
            ]
    },
    {
        header: '用印申請管理',
        icon: RubberStampIcon,
        subItems: [
            {
                title: "用印登記簿",
                to: "/main/StampApplyReport",
            }
        ],
    },
    {
        header: '費用請款管理',
        icon: PremiumRightsIcon,
        subItems:
            [
                {
                    title: "差旅費登記簿",
                    to: "/main/TravelExpenseReport",
                },
                {
                    title: "請款登記簿",
                    to: "/main/InvoiceReport",
                }
            ]
    },
    {
        header: '系統後台管理',
        icon: FileAnalyticsIcon,
        subItems:
            [
                {
                    title: "員工帳號管理",
                    to: "/main/system/UserInfo",
                },
                {
                    title: "合作單位管理",
                    to: "/main/CooperationUnit",
                },
                {
                    title: "公文管理",
                    to: "/main/Annex",
                }
            ]
    }
];

export default sidebarItem;

