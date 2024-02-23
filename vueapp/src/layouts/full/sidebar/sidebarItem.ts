import {
    HomeIcon, RubberStampIcon,  SettingsIcon, ClipboardTextIcon,
    MoneybagIcon, MapPinFilledIcon, MoodPlusIcon
} from 'vue-tabler-icons';


const sidebarItem = [
    {
        header: "首頁",
        icon: HomeIcon,
        to: "/main/dashboard",
    },
    {
        header: '基本資料管理',
        icon: ClipboardTextIcon,
        subItems:
            [
                
                {
                    title: "帳號管理",
                    to: "/main/UserAccount",
                },
                {
                    title: "個人資料管理",
                    to: "/main/UserInfo",
                }
            ]
    },
    {
        header: '考勤資料管理',
        icon: MapPinFilledIcon,
        subItems:
            [
                {
                    title: "請休管理",
                    to: "/main/TakeLeave",
                },
                {
                    title: "特休管理",
                    to: "/main/AnnualLeave",
                },
                {
                    title: "外勤管理",
                    to: "/main/FieldWork",
                }
            ]
    },
    {
        header: '用印申請管理',
        icon: RubberStampIcon,
        to: "/main/StampApply"
    },
    {
        header: '費用申請管理',
        icon: MoneybagIcon,
        subItems:
            [
                {
                    title: "費用申請管理",
                    to: "/main/FeeApply",
                },
                {
                    title: "費用審核管理",
                    to: "/main/FeeApplyApproval",
                }
            ]
    },
    {
        header: '公司福利',
        icon: MoodPlusIcon,
        subItems:
            [
                {
                    title: "福利金",
                    to: "/main/CompanyBenefits",
                },
                {
                    title: "投票",
                    to: "/main/CompanyVote",
                }
            ]
    },
    {
        header: '系統後台管理',
        icon: SettingsIcon,
        subItems:
            [
                {
                    title: "行事曆設定",
                    to: "/main/EventCalendar",
                },
                {
                    title: "用印管理",
                    to: "/main/StampManage",
                },
                {
                    title: "公告管理",
                    to: "/main/AnnouncePublish",
                },
                {
                    title: "帳號管理",
                    to: "/main/SystemAccount",
                },
                {
                    title: "權限設定",
                    to: "/main/PermissionSetting",
                },
                {
                    title: "外勤地點管理",
                    to: "/main/FieldLocation",
                },
                {
                    title: "專案名稱管理",
                    to: "/main/ProjectManagement",
                },
            ]
    }
];

export default sidebarItem;

