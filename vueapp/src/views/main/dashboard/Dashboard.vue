<template>
    <v-row>
        <v-col cols="12" lg="4" class="d-flex align-items-stretch">
            <SignInTable />
        </v-col>
        <v-col cols="12" lg="8" class="d-flex align-items-stretch">
            <EventCalendar />
        </v-col>
    </v-row>
</template>


<script setup lang="ts">
    import SignInTable from "@/views/main/dashboard/dashboardComponents/SignInTable.vue";
    import EventCalendar from "@/views/main/dashboard/dashboardComponents/EventCalendar.vue";
</script>



