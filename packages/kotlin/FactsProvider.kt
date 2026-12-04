package com.persianfact

import android.content.Context
import org.json.JSONArray
import kotlin.random.Random

data class Fact(
    val id: Int,
    val topic: String,
    val topicFa: String,
    val text: String
)

class FactsProvider(context: Context, assetFileName: String = "facts.json") {
    private val facts: List<Fact>
    private val seenIds = mutableSetOf<Int>()

    init {
        val jsonString = context.assets.open(assetFileName)
            .bufferedReader(Charsets.UTF_8)
            .use { it.readText() }

        val jsonArray = JSONArray(jsonString)
        val list = ArrayList<Fact>(jsonArray.length())

        for (i in 0 until jsonArray.length()) {
            val obj = jsonArray.getJSONObject(i)
            list.add(
                Fact(
                    id = obj.getInt("id"),
                    topic = obj.getString("topic"),
                    topicFa = obj.getString("topic_fa"),
                    text = obj.getString("text")
                )
            )
        }
        facts = list
    }

    fun getRandomFact(topic: String? = null): Fact? {
        val pool = if (topic.isNullOrBlank()) {
            facts
        } else {
            facts.filter {
                it.topic.equals(topic, ignoreCase = true) || it.topicFa == topic
            }
        }

        if (pool.isEmpty()) return null

        var unseen = pool.filter { it.id !in seenIds }
        if (unseen.isEmpty()) {
            pool.forEach { seenIds.remove(it.id) }
            unseen = pool
        }

        val picked = unseen[Random.nextInt(unseen.size)]
        seenIds.add(picked.id)
        return picked
    }

    fun getTopics(): List<Pair<String, String>> =
        facts.map { it.topic to it.topicFa }.distinct()

    fun resetHistory() {
        seenIds.clear()
    }
}
