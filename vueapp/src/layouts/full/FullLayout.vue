<template>
    <v-app>
        <div class="wrapper">
            <SidebarVue />

            <v-main>
                <v-container fluid class="page-wrapper">
                    <div class="header">
                        <h1 class="header-title">
                            {{ heading }}
                            <Breadcrumbs style="display: inline-block;" />
                        </h1>
                    </div>
                    <RouterView />
                </v-container>
            </v-main>
        </div>
    </v-app>
</template>


<script setup lang="ts">
    import { ref, onMounted, watch } from "vue";
    import { get, type ApiResponse } from '@/services/api';
    import { useRouter } from "vue-router";
    import { useStore } from 'vuex';
    import { type AuthViewModel } from '@/types/apiInterface';
    import SidebarVue from "./sidebar/Sidebar.vue";
    import Breadcrumbs from "./breadcrumbs/Breadcrumbs.vue";

    const store = useStore();
    const { currentRoute } = useRouter();
    const heading = ref('');

    watch(() => currentRoute.value.meta.title, () => {
        getHeading();
    });

    onMounted(async () => {
        getHeading();
        await getAuthority()
    });

    const getHeading = () => {
        heading.value = currentRoute.value.meta.title as string;
    };

    const getAuthority = async () => {
        const url = '/api/Main/Authority/GetByUser';

        try {
            const response: ApiResponse<AuthViewModel> = await get<AuthViewModel>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data) {
                    localStorage.setItem('userGroup', JSON.stringify(data.GroupId));
                    localStorage.setItem('userAuth', JSON.stringify(data.AuthList));
                    store.commit('SET_AUTH', data.AuthList);
                    store.commit('SET_ROLE', data.GroupId);
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };
</script>


<style>
    .header {
        margin-bottom: 3rem;
        position: relative;
        height: 40px;

    }
 

   
    .header-title {
        font-size: 70px;
        font-weight: 600;
        color: #fff;
        line-height: 0.2;
        margin: 0;
    }


        .header-title .breadcrumb {
            font-size: 15px; /* 麵包屑變小 */
            vertical-align: middle; /* 垂直置中 */
            display: inline-block; /* 與字同行 */
            margin-left: 1rem; /* 與標題之間的距離 */
            opacity: 0.6; /* 顏色變淡（可視需求） */
        }

</style>