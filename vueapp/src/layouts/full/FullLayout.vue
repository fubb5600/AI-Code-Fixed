<template>
    <v-app>
        <div class="wrapper">
            <SidebarVue />

            <v-main>
                <v-container fluid class="page-wrapper">
                    <div class="header">
                        <h1 class="header-title">{{ heading }}</h1>
                        <Breadcrumbs style="display: inline-block;"/>
                    </div>
                    <RouterView />
                </v-container>
            </v-main>
        </div>
    </v-app>
</template>


<script setup lang="ts">
    import { ref, onMounted, watch } from "vue";
    import { useRouter } from "vue-router";
    import SidebarVue from "./sidebar/Sidebar.vue";
    import Breadcrumbs from "./breadcrumbs/Breadcrumbs.vue";

    const { currentRoute } = useRouter();
    const heading = ref('');

    const getHeading = () => {
        heading.value = currentRoute.value.meta.title as string;
    };

    onMounted(() => {
        getHeading();
    });

    watch(() => currentRoute.value.meta.title, () => {
        getHeading();
    });
</script>


<style>
    .header {
        margin-bottom:3rem;
        position:relative;
    }

    .header-title {
        color: #fff;
        font-weight: 600;
        line-height: 1.2;
        margin-bottom: .5rem;
        margin-top: 0;
    }   
</style>