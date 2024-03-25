import {
    HomeIcon, RubberStampIcon,  SettingsIcon, ClipboardTextIcon,
    MoneybagIcon, MapPinFilledIcon, MoodPlusIcon
} from 'vue-tabler-icons';


const sidebarItem = [
    {
        header: "首頁",
        icon: HomeIcon,
        to: "/main/dashboard",
        permission: [0]
    },
    {
        header: '基本資料管理',
        icon: ClipboardTextIcon,
        subItems:
            [
                {
                    title: "個人帳號管理",
                    to: "/main/UserAccount",
                    permission: [1,2,3,4]
                },
                {
                    title: "個人資料管理",
                    to: "/main/PersonalInfo",
                    permission: [5, 6, 7, 8]
                }
            ],
        permission: [1, 2, 3,4, 5, 6, 7, 8]
    },
    {
        header: '考勤資料管理',
        icon: MapPinFilledIcon,
        subItems:
            [
                {
                    title: "請休管理",
                    to: "/main/TakeLeave",
                    permission: [9, 10, 11, 12, 13]
                },
                {
                    title: "特休管理",
                    to: "/main/AnnualLeave",
                    permission: [14, 15, 16, 17, 18]
                },
                {
                    title: "外勤管理",
                    to: "/main/FieldWork",
                    permission: [19, 20, 21, 22]
                }
            ],
        permission: [9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22]
    },
    {
        header: '用印申請管理',
        icon: RubberStampIcon,
        to: "/main/StampApply",
        permission: [23, 24, 25, 26, 27]
    },
    {
        header: '費用申請管理',
        icon: MoneybagIcon,
        subItems:
            [
                {
                    title: "費用申請管理",
                    to: "/main/FeeApply",
                    permission: [28, 29, 30, 31, 32, 33, 34]
                }
            ],
        permission: [28, 29, 30, 31, 32, 33, 34]
    },
    {
        header: '公司福利',
        icon: MoodPlusIcon,
        subItems:
            [
                {
                    title: "福利金",
                    to: "/main/CompanyBenefits",
                    permission: [35, 36, 37, 38, 39]
                },
                {
                    title: "投票",
                    to: "/main/CompanyVote",
                    permission: [0]
                }
            ],
        permission: [35, 36, 37, 38, 39]
    },
    {
        header: '系統後台管理',
        icon: SettingsIcon,
        subItems:
            [
                {
                    title: "行事曆設定",
                    to: "/main/EventCalendar",
                    permission: [0]
                },
                {
                    title: "用印管理",
                    to: "/main/StampManage",
                    permission: [40, 41, 42 ,43, 44, 45, 46, 47]
                },
                {
                    title: "公告管理",
                    to: "/main/AnnouncePublish",
                    permission: [48, 49, 50, 51]
                },
                {
                    title: "帳號管理",
                    to: "/main/SystemAccount",
                    permission: [52, 53, 54, 55]
                },
                {
                    title: "權限設定",
                    to: "/main/Authority",
                    permission: [56, 57, 58]
                },
                {
                    title: "外勤地點管理",
                    to: "/main/FieldLocation",
                    permission: [59, 60, 61, 62]
                },
                {
                    title: "專案名稱管理",
                    to: "/main/ProjectManagement",
                    permission: [63, 64, 65, 66]
                },
            ],
        permission: [40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66]
    }
];

export default sidebarItem;

