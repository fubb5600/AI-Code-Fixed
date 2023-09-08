<template>
    <!--有下拉-->
    <v-list-group v-if="item.header"
                  :key="index"
                  :value="item.header">
        <template v-slot:activator="{ props }">
            <v-list-item v-bind="props" rounded="lg" class="mb-1">
                <template v-slot:prepend>
                    <Icon :item="item.icon" :level="level" />
                </template>
                {{ item.header }}
            </v-list-item>
        </template>
        <v-list-item v-for="(subItem, j) in item.subItems"
                     :key="j"
                     :value="subItem.title"
                     :title="subItem.title"
                     :to="subItem.to"
                     class="ml-5">
        </v-list-item>
    </v-list-group>

    <!--無下拉-->
    <v-list-item v-else
                 :to="item.to" rounded="lg" class="mb-1">
        <template v-slot:prepend>
            <Icon :item="item.icon" :level="level" />
        </template>
        {{ item.title }}
    </v-list-item>
</template>



<script setup lang="ts">
    import { ref } from 'vue';
    import sidebarItems from "../sidebarItem";
    import Icon from '../Icon.vue';

    const sidebarMenu = ref(sidebarItems);
    const props = defineProps({
            item: Object,
            level: Number,
    });
</script>

