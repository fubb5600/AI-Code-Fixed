import { createApp } from 'vue'
import App from './App.vue'
import router from './router'; // 引入 Vue Router 相關配置
import store from './store'; // 引入 Vuex 相關配置
import axios from 'axios'; // 引入 Axios
import vuetify from './plugins/vuetify'; // 引入 Vuetify 相關配置
import "@/scss/style.scss";
import '@mdi/font/css/materialdesignicons.css'; // 引入 字體圖標
import { VDataTable } from "vuetify/labs/VDataTable";

// 打包後網址調整
axios.defaults.baseURL = process.env.NODE_ENV === 'production' ? '/StaffOpsPortal/' : '/';

const app = createApp(App);

// 使用 Vue Router
app.use(router);

// 使用 Vuex
app.use(store);

// 使用 Vuetify
app.use(vuetify);

app.component('VDataTable', VDataTable);

app.mount('#app');