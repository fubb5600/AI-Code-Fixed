import { createApp } from 'vue'
import App from './App.vue'
import router from './router'; // 引入 Vue Router 相關配置
import store from './store'; // 引入 Vuex 相關配置
import axios from 'axios'; // 引入 Axios
import vuetify from './plugins/vuetify'; // 引入 Vuetify 相關配置
import "@/scss/style.scss";
import '@mdi/font/css/materialdesignicons.css'; // 引入 字體圖標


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
        if (error.response.data.Data.Data && error.response.data.Data.Data === 'NoPermissions') {
            router.push({ name: 'Dashboard' });
        }
        else {
            // 清除 JWT Token
            localStorage.removeItem('jwtToken');
            router.push({ name: 'Login' });
        }
    }
    return Promise.reject(error);
});


const app = createApp(App);

// 自製全域 權限指令
// el => 應用 can 指令的元素。 binding => 使用指令透過元素傳遞的值 。vnode => Vue 編譯器產生的虛擬節點。
app.directive('permission', (el, binding, vnode) => {
    const permissions = store.state.Auth as any;

    if (permissions == null) {
        return vnode.el.hidden = true;
    }

    const isIcon = el.className.includes('v-icon');
    const hasPermission = binding.value.includes(0) || permissions.some((obj: any) => binding.value.includes(obj));

    if (isIcon) {
        return vnode.el.hidden = !hasPermission;
    } else {
        return el.disabled = !hasPermission;
    }
});   

// 使用 Vue Router
app.use(router);

// 使用 Vuex
app.use(store);

// 使用 Vuetify
app.use(vuetify);

app.mount('#app');