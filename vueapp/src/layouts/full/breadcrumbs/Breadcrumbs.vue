<template>
    <v-breadcrumbs class="breadcrumb" :items="breadcrumbList">
        <template v-slot:title="{ item }">
            <v-breadcrumbs-item :to="item.path"
                                exact>
                  {{ item.meta!.title }}
            </v-breadcrumbs-item>
        </template>
    </v-breadcrumbs>
</template>



<script setup lang="ts">
    import { ref, onMounted, watch } from "vue";
    import { useRouter, type RouteLocationMatched } from "vue-router";

    const { currentRoute } = useRouter();
    const breadcrumbList = ref<RouteLocationMatched[]>([])


    const isHome = () => {
        return currentRoute.value.name === 'Home' || currentRoute.value.name === 'Dashboard'
    };

    const getBreadCrumb = () => {
        let matched = currentRoute.value.matched.filter((item) => item.meta && item.meta.title && item.children.length !== 1);
        let mainTitle = currentRoute.value.meta.main;
    
        if (!isHome()) {
            matched = [{ path: '/', meta: { title: '首頁' } }, { path: '', meta: { title: mainTitle } } as any].concat(matched);
        }
     
        breadcrumbList.value = matched;
        console.log(breadcrumbList.value);
    };

    watch(() => currentRoute.value.path, () => {
        getBreadCrumb();
    });

    onMounted(() => {
        getBreadCrumb();
    });
</script>


<style scoped>
    ul,li {
        margin: 0px;
        padding: 0px;
        list-style: none;
    }

    .v-breadcrumbs-item {
        padding: 0 !important;
    }

    .breadcrumb {
        color: #fff;

    }
</style>