import { createApp } from 'vue'
import App from './App.vue'
import router from './router'; // 引入 Vue Router 相關配置
import store from './store'; // 引入 Vuex 相關配置
import axios from 'axios'; // 引入 Axios
import vuetify from './plugins/vuetify'; // 引入 Vuetify 相關配置
import "@/scss/style.scss";
import '@mdi/font/css/materialdesignicons.css'; // 引入 字體圖標
import hasPermission from '@/utils/hasPermissionUtils';


// 打包後網址調整
axios.defaults.baseURL = process.env.NODE_ENV === 'production' ? '/StaffOpsPortal/' : '/';

// 在這裡設定 Axios 的攔截器
axios.interceptors.request.use(config => {
    const jwtToken = localStorage.getItem('jwtToken');
    if (jwtToken) {
        config.headers.Authorization = `Bearer ${jwtToken}`;
    }
    return config;
});

axios.interceptors.response.use(response => {
    return response;
}, error => {
    if (error.response && error.response.status === 401) {
        // 清除 JWT Token
        localStorage.removeItem('jwtToken');
        router.push({ name: 'Login' });
    }
    return Promise.reject(error);
});

// 自定義聲明
declare module '@vue/runtime-core' {
    interface ComponentCustomProperties {
        $hasPermission: any
    }
}

const app = createApp(App);

app.config.globalProperties.$hasPermission = hasPermission; // 權限過濾

// 使用 Vue Router
app.use(router);

// 使用 Vuex
app.use(store);

// 使用 Vuetify
app.use(vuetify);

app.mount('#app');